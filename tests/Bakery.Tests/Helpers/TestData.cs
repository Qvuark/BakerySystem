using Bakery.Core.DTOs.Orders;
using Bakery.Core.Entities;
using Bakery.Core.Enums;

namespace Bakery.Tests.Helpers;

public static class TestData
{
    public static Ingredient Ingredient(string name = "Flour", decimal stock = 5000m, decimal min = 500m)
        => new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            Unit = "g",
            StockQuantity = stock,
            MinStock = min,
            PricePerUnit = 0.05m,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

    public static Product Product(
        string name = "Croissant",
        decimal price = 35m,
        int prepTime = 15,
        bool isAvailable = true,
        bool isArchived = false,
        IEnumerable<ProductIngredient>? recipe = null)
    {
        var p = new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            Price = price,
            PrepTimeMinutes = prepTime,
            IsAvailable = isAvailable,
            IsArchived = isArchived,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        p.ProductIngredients = (recipe ?? []).Select(r => { r.ProductId = p.Id; return r; }).ToList();
        return p;
    }

    public static ProductIngredient Recipe(Ingredient ingredient, decimal qty = 100m)
        => new() { IngredientId = ingredient.Id, Ingredient = ingredient, Quantity = qty };

    public static PlaceOrderRequest OrderRequest(
        string? promoCode = null,
        IEnumerable<(Guid productId, int qty)>? items = null)
        => new()
        {
            CustomerName = "Test Customer",
            CustomerPhone = "+1234567890",
            PromoCode = promoCode,
            Items = (items ?? []).Select(i => new OrderItemRequest { ProductId = i.productId, Quantity = i.qty }).ToList()
        };

    public static PromoCode ActivePromo(string code = "SAVE10", decimal discount = 10m)
        => new()
        {
            Id = Guid.NewGuid(),
            Code = code,
            DiscountPercent = discount,
            IsActive = true,
            ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
            ValidTo = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)),
            MaxUses = 100,
            CurrentUses = 0,
            CreatedAt = DateTimeOffset.UtcNow
        };

    public static Order NewOrder(Product product, int qty = 1, PromoCode? promo = null)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            Status = OrderStatus.New,
            CustomerName = "Test",
            CustomerPhone = "+1234567890",
            TotalPrice = product.Price * qty,
            DiscountAmount = 0m,
            FinalPrice = product.Price * qty,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            EstimatedReadyAt = DateTimeOffset.UtcNow.AddMinutes(product.PrepTimeMinutes),
            PromoCode = promo
        };
        order.Items =
        [
            new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = qty,
                PriceAtOrder = product.Price,
                Product = product
            }
        ];
        return order;
    }
}
