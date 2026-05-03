using Bakery.Core.DTOs.Inventory;
using Bakery.Core.Entities;
using Bakery.Core.Enums;
using Bakery.Core.Exceptions;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Core.Services;
using Bakery.Tests.Helpers;
using Moq;

namespace Bakery.Tests.Services;

public class InventoryServiceTests
{
    private readonly Mock<IIngredientRepository> _ingredientRepo = new();
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly Mock<IInventoryAuditLogRepository> _auditRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private InventoryService CreateSut() =>
        new(_ingredientRepo.Object, _productRepo.Object, _auditRepo.Object, _uow.Object);

    private void SetupUow()
    {
        _uow.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
        _uow.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uow.Setup(u => u.RollbackAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
    }

    // ─── SupplyAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task Supply_ValidIngredient_IncreasesStockAndCreatesLog()
    {
        var ingredient = TestData.Ingredient("Flour", stock: 1000m);
        var request = new SupplyRequest
        {
            Items = [new SupplyItemRequest { IngredientId = ingredient.Id, Quantity = 500m }]
        };

        _ingredientRepo.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([ingredient]);
        _productRepo.Setup(r => r.GetByIngredientIdsWithRecipesAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _auditRepo.Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<InventoryAuditLog>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SetupUow();

        var sut = CreateSut();
        var result = await sut.SupplyAsync(request);

        Assert.Equal(1500m, ingredient.StockQuantity);
        Assert.Single(result.Items);
        Assert.Equal(1000m, result.Items[0].StockBefore);
        Assert.Equal(1500m, result.Items[0].StockAfter);
        _auditRepo.Verify(r => r.AddRangeAsync(
            It.Is<IEnumerable<InventoryAuditLog>>(logs => logs.All(l => l.Operation == AuditOperation.Supply)),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Supply_IngredientNotFound_ThrowsNotFoundException()
    {
        var request = new SupplyRequest
        {
            Items = [new SupplyItemRequest { IngredientId = Guid.NewGuid(), Quantity = 100m }]
        };
        _ingredientRepo.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var sut = CreateSut();
        await Assert.ThrowsAsync<NotFoundException>(() => sut.SupplyAsync(request));
    }

    // ─── RecalculateAvailabilityAsync ──────────────────────────────────────

    [Fact]
    public async Task RecalculateAvailability_AllIngredientsSufficient_ProductBecomesAvailable()
    {
        var flour = TestData.Ingredient("Flour", stock: 5000m);
        var product = TestData.Product(isAvailable: false, recipe: [TestData.Recipe(flour, 100m)]);

        _productRepo.Setup(r => r.GetByIngredientIdsWithRecipesAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);

        var sut = CreateSut();
        await sut.RecalculateAvailabilityAsync([flour.Id]);

        Assert.True(product.IsAvailable);
    }

    [Fact]
    public async Task RecalculateAvailability_OneIngredientBelowThreshold_ProductBecomesUnavailable()
    {
        var flour = TestData.Ingredient("Flour", stock: 50m);
        var product = TestData.Product(isAvailable: true, recipe: [TestData.Recipe(flour, 100m)]);

        _productRepo.Setup(r => r.GetByIngredientIdsWithRecipesAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);

        var sut = CreateSut();
        await sut.RecalculateAvailabilityAsync([flour.Id]);

        Assert.False(product.IsAvailable);
    }

    [Fact]
    public async Task RecalculateAvailability_MultipleIngredients_OneShort_ProductUnavailable()
    {
        var flour = TestData.Ingredient("Flour", stock: 5000m);
        var sugar = TestData.Ingredient("Sugar", stock: 10m);
        var product = TestData.Product(isAvailable: true, recipe: [TestData.Recipe(flour, 100m), TestData.Recipe(sugar, 50m)]);

        _productRepo.Setup(r => r.GetByIngredientIdsWithRecipesAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([product]);

        var sut = CreateSut();
        await sut.RecalculateAvailabilityAsync([flour.Id, sugar.Id]);

        Assert.False(product.IsAvailable);
    }
}
