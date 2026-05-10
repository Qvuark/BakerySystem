using Bakery.Core.Entities;
using Bakery.Core.Enums;
using Bakery.Core.Exceptions;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Core.Services;
using Bakery.Core.DTOs.Orders;
using Bakery.Tests.Helpers;
using Moq;

namespace Bakery.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepo = new();
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly Mock<IPromoCodeRepository> _promoRepo = new();
    private readonly Mock<IInventoryAuditLogRepository> _auditRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IInventoryService> _inventoryService = new();
    private readonly Mock<IPromoCodeService> _promoService = new();
    private readonly Mock<IOrderNotificationService> _notifications = new();
    private readonly Mock<TimeProvider> _clock = new();

    public OrderServiceTests()
    {
        // Monday 2024-01-08 10:00 UTC = 12:00 Kyiv — safely within business hours
        _clock.Setup(c => c.GetUtcNow())
              .Returns(new DateTimeOffset(2024, 1, 8, 10, 0, 0, TimeSpan.Zero));
    }

    private OrderService CreateSut() => new(
        _inventoryService.Object,
        _promoService.Object,
        _orderRepo.Object,
        _promoRepo.Object,
        _productRepo.Object,
        _auditRepo.Object,
        _uow.Object,
        _notifications.Object,
        _clock.Object
    );

    private void SetupUow()
    {
        _uow.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
        _uow.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uow.Setup(u => u.RollbackAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
    }

    private void SetupAuditAndInventory()
    {
        _auditRepo.Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<InventoryAuditLog>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _inventoryService.Setup(s => s.RecalculateAvailabilityAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    // ─── PlaceOrderAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task PlaceOrder_HappyPath_SavesOrderAndNotifies()
    {
        var flour = TestData.Ingredient("Flour", stock: 5000m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour, qty: 100m)]);
        var request = TestData.OrderRequest(items: [(product.Id, 2)]);

        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);
        _orderRepo.Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _notifications.Setup(n => n.NotifyOrderCreatedAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SetupAuditAndInventory();
        SetupUow();

        var sut = CreateSut();
        var result = await sut.PlaceOrderAsync(request);

        Assert.NotNull(result);
        Assert.Equal(product.Price * 2, result.FinalPrice);
        _orderRepo.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        _notifications.Verify(n => n.NotifyOrderCreatedAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PlaceOrder_WithPromo_AppliesDiscountAndIncrementsUses()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(price: 100m, recipe: [TestData.Recipe(flour, 50m)]);
        var promo = TestData.ActivePromo("SAVE10", discount: 10m);
        var request = TestData.OrderRequest(promoCode: "SAVE10", items: [(product.Id, 1)]);

        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);
        _promoService.Setup(s => s.ValidateAsync("SAVE10", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Core.DTOs.PromoCodes.PromoValidationResult { IsValid = true, DiscountPercent = 10m });
        _promoRepo.Setup(r => r.GetByCodeAsync("SAVE10", It.IsAny<CancellationToken>()))
            .ReturnsAsync(promo);
        _orderRepo.Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _notifications.Setup(n => n.NotifyOrderCreatedAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SetupAuditAndInventory();
        SetupUow();

        var sut = CreateSut();
        var result = await sut.PlaceOrderAsync(request);

        Assert.Equal(90m, result.FinalPrice);
        Assert.Equal(10m, result.DiscountAmount);
        Assert.Equal(1, promo.CurrentUses);
    }

    [Fact]
    public async Task PlaceOrder_TwoProductsShareIngredient_DeductedWithSummedQty()
    {
        var flour = TestData.Ingredient("Flour", stock: 5000m);
        var p1 = TestData.Product("P1", recipe: [TestData.Recipe(flour, 100m)]);
        var p2 = TestData.Product("P2", recipe: [TestData.Recipe(flour, 200m)]);
        var request = TestData.OrderRequest(items: [(p1.Id, 1), (p2.Id, 1)]);

        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([p1, p2]);
        _orderRepo.Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _notifications.Setup(n => n.NotifyOrderCreatedAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SetupAuditAndInventory();
        SetupUow();

        var sut = CreateSut();
        await sut.PlaceOrderAsync(request);

        Assert.Equal(4700m, flour.StockQuantity); // 5000 - (100 + 200)
    }

    [Fact]
    public async Task PlaceOrder_InsufficientStock_ThrowsAndDoesNotSaveOrder()
    {
        var flour = TestData.Ingredient("Flour", stock: 50m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour, 100m)]);
        var request = TestData.OrderRequest(items: [(product.Id, 1)]);

        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);

        var sut = CreateSut();
        await Assert.ThrowsAsync<InsufficientStockException>(() => sut.PlaceOrderAsync(request));

        _orderRepo.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        _notifications.Verify(n => n.NotifyOrderCreatedAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PlaceOrder_TwoIngredientsInsufficient_ExceptionContainsBoth()
    {
        var flour = TestData.Ingredient("Flour", stock: 50m);
        var sugar = TestData.Ingredient("Sugar", stock: 10m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour, 100m), TestData.Recipe(sugar, 50m)]);
        var request = TestData.OrderRequest(items: [(product.Id, 1)]);

        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);

        var sut = CreateSut();
        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() => sut.PlaceOrderAsync(request));

        Assert.Equal(2, ex.Items.Count);
    }

    [Fact]
    public async Task PlaceOrder_ProductNotFound_ThrowsNotFoundException()
    {
        var request = TestData.OrderRequest(items: [(Guid.NewGuid(), 1)]);
        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var sut = CreateSut();
        await Assert.ThrowsAsync<NotFoundException>(() => sut.PlaceOrderAsync(request));
    }

    [Fact]
    public async Task PlaceOrder_ArchivedProduct_ThrowsProductUnavailableException()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(isArchived: true, recipe: [TestData.Recipe(flour)]);
        var request = TestData.OrderRequest(items: [(product.Id, 1)]);

        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);

        var sut = CreateSut();
        await Assert.ThrowsAsync<ProductUnavailableException>(() => sut.PlaceOrderAsync(request));
    }

    [Fact]
    public async Task PlaceOrder_UnavailableProduct_ThrowsProductUnavailableException()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(isAvailable: false, recipe: [TestData.Recipe(flour)]);
        var request = TestData.OrderRequest(items: [(product.Id, 1)]);

        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);

        var sut = CreateSut();
        await Assert.ThrowsAsync<ProductUnavailableException>(() => sut.PlaceOrderAsync(request));
    }

    [Fact]
    public async Task PlaceOrder_EmptyItems_ThrowsOrderEmptyException()
    {
        var request = new PlaceOrderRequest { CustomerName = "Test", CustomerPhone = "+1", Items = [] };
        var sut = CreateSut();
        await Assert.ThrowsAsync<OrderEmptyException>(() => sut.PlaceOrderAsync(request));
    }

    [Fact]
    public async Task PlaceOrder_TooManyItems_ThrowsOrderTooLargeException()
    {
        var request = new PlaceOrderRequest
        {
            CustomerName = "Test",
            CustomerPhone = "+1",
            Items = Enumerable.Range(0, 21)
                .Select(_ => new OrderItemRequest { ProductId = Guid.NewGuid(), Quantity = 1 })
                .ToList()
        };
        var sut = CreateSut();
        await Assert.ThrowsAsync<OrderTooLargeException>(() => sut.PlaceOrderAsync(request));
    }

    [Fact]
    public async Task PlaceOrder_ZeroQuantity_ThrowsInvalidQuantityException()
    {
        var request = new PlaceOrderRequest
        {
            CustomerName = "Test",
            CustomerPhone = "+1",
            Items = [new OrderItemRequest { ProductId = Guid.NewGuid(), Quantity = 0 }]
        };
        var sut = CreateSut();
        await Assert.ThrowsAsync<InvalidQuantityException>(() => sut.PlaceOrderAsync(request));
    }

    [Fact]
    public async Task PlaceOrder_InvalidPromo_ThrowsPromoCodeExceptionAndDoesNotNotify()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour)]);
        var request = TestData.OrderRequest(promoCode: "BAD", items: [(product.Id, 1)]);

        _productRepo.Setup(r => r.GetWithRecipesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);
        _promoService.Setup(s => s.ValidateAsync("BAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Core.DTOs.PromoCodes.PromoValidationResult { IsValid = false, ErrorCode = "PROMO_NOT_FOUND" });

        var sut = CreateSut();
        await Assert.ThrowsAsync<PromoCodeException>(() => sut.PlaceOrderAsync(request));

        _notifications.Verify(n => n.NotifyOrderCreatedAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ─── ChangeStatusAsync ─────────────────────────────────────────────────

    [Fact]
    public async Task ChangeStatus_NewToInProgress_SavesAndNotifies()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour)]);
        var order = TestData.NewOrder(product);

        _orderRepo.Setup(r => r.GetByIdWithItemsAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
        _notifications.Setup(n => n.NotifyOrderStatusChangedAsync(order.Id, OrderStatus.New, OrderStatus.InProgress, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();
        var result = await sut.ChangeStatusAsync(order.Id, new ChangeStatusRequest { NewStatus = "InProgress" });

        Assert.Equal("InProgress", result.Status);
        _notifications.Verify(n => n.NotifyOrderStatusChangedAsync(order.Id, OrderStatus.New, OrderStatus.InProgress, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangeStatus_ReadyToNew_ThrowsInvalidStatusTransitionException()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour)]);
        var order = TestData.NewOrder(product);
        order.Status = OrderStatus.Ready;

        _orderRepo.Setup(r => r.GetByIdWithItemsAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var sut = CreateSut();
        await Assert.ThrowsAsync<InvalidStatusTransitionException>(
            () => sut.ChangeStatusAsync(order.Id, new ChangeStatusRequest { NewStatus = "New" }));
    }

    [Fact]
    public async Task ChangeStatus_NonExistentOrder_ThrowsNotFoundException()
    {
        _orderRepo.Setup(r => r.GetByIdWithItemsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var sut = CreateSut();
        await Assert.ThrowsAsync<NotFoundException>(
            () => sut.ChangeStatusAsync(Guid.NewGuid(), new ChangeStatusRequest { NewStatus = "InProgress" }));
    }

    // ─── CancelOrderAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task CancelOrder_NewOrder_CancelsStockReturnedAndNotifies()
    {
        var flour = TestData.Ingredient("Flour", stock: 4800m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour, 100m)]);
        var order = TestData.NewOrder(product, qty: 2);

        _orderRepo.Setup(r => r.GetByIdWithEverythingAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        _notifications.Setup(n => n.NotifyOrderStatusChangedAsync(order.Id, OrderStatus.New, OrderStatus.Cancelled, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SetupAuditAndInventory();
        SetupUow();

        var sut = CreateSut();
        var result = await sut.CancelOrderAsync(order.Id);

        Assert.Equal("Cancelled", result.Status);
        Assert.Equal(5000m, flour.StockQuantity); // 4800 + 2*100
        _notifications.Verify(n => n.NotifyOrderStatusChangedAsync(order.Id, OrderStatus.New, OrderStatus.Cancelled, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelOrder_WithPromo_DecrementsPromoUses()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour, 50m)]);
        var promo = TestData.ActivePromo();
        promo.CurrentUses = 1;
        var order = TestData.NewOrder(product, promo: promo);

        _orderRepo.Setup(r => r.GetByIdWithEverythingAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        _notifications.Setup(n => n.NotifyOrderStatusChangedAsync(It.IsAny<Guid>(), It.IsAny<OrderStatus>(), It.IsAny<OrderStatus>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SetupAuditAndInventory();
        SetupUow();

        var sut = CreateSut();
        await sut.CancelOrderAsync(order.Id);

        Assert.Equal(0, promo.CurrentUses);
    }

    [Fact]
    public async Task CancelOrder_InProgressOrder_ThrowsCancelNotAllowedException()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour)]);
        var order = TestData.NewOrder(product);
        order.Status = OrderStatus.InProgress;

        _orderRepo.Setup(r => r.GetByIdWithEverythingAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var sut = CreateSut();
        await Assert.ThrowsAsync<CancelNotAllowedException>(() => sut.CancelOrderAsync(order.Id));
    }

    [Fact]
    public async Task CancelOrder_NonExistentOrder_ThrowsNotFoundException()
    {
        _orderRepo.Setup(r => r.GetByIdWithEverythingAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var sut = CreateSut();
        await Assert.ThrowsAsync<NotFoundException>(() => sut.CancelOrderAsync(Guid.NewGuid()));
    }

    // ─── AutoCancelAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task AutoCancel_NewOrder_SetsAutoCancelledAndNotifies()
    {
        var flour = TestData.Ingredient("Flour", stock: 4800m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour, 100m)]);
        var order = TestData.NewOrder(product, qty: 2);

        _orderRepo.Setup(r => r.GetByIdWithEverythingAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        _notifications.Setup(n => n.NotifyOrderStatusChangedAsync(order.Id, OrderStatus.New, OrderStatus.AutoCancelled, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SetupAuditAndInventory();
        SetupUow();

        var sut = CreateSut();
        await sut.AutoCancelAsync(order.Id);

        Assert.Equal(OrderStatus.AutoCancelled, order.Status);
        Assert.Equal(5000m, flour.StockQuantity); // 4800 + 2*100
        _notifications.Verify(n => n.NotifyOrderStatusChangedAsync(order.Id, OrderStatus.New, OrderStatus.AutoCancelled, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AutoCancel_AlreadyInProgress_ReturnsWithoutNotifying()
    {
        var flour = TestData.Ingredient(stock: 5000m);
        var product = TestData.Product(recipe: [TestData.Recipe(flour)]);
        var order = TestData.NewOrder(product);
        order.Status = OrderStatus.InProgress;

        _orderRepo.Setup(r => r.GetByIdWithEverythingAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var sut = CreateSut();
        await sut.AutoCancelAsync(order.Id);

        _notifications.Verify(n => n.NotifyOrderStatusChangedAsync(It.IsAny<Guid>(), It.IsAny<OrderStatus>(), It.IsAny<OrderStatus>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AutoCancel_OrderNotFound_ReturnsWithoutNotifying()
    {
        _orderRepo.Setup(r => r.GetByIdWithEverythingAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var sut = CreateSut();
        await sut.AutoCancelAsync(Guid.NewGuid());

        _notifications.Verify(n => n.NotifyOrderStatusChangedAsync(It.IsAny<Guid>(), It.IsAny<OrderStatus>(), It.IsAny<OrderStatus>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
