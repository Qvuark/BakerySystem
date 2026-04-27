namespace Bakery.Infrastructure.Persistence;

using Bakery.Core.Entities;
using Microsoft.EntityFrameworkCore;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Ingredients.AnyAsync())
            return;
        var flour = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = "Борошно",
            Unit = "г",
            StockQuantity = 10000,
            MinStock = 1000,
            PricePerUnit = 0.05m,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };
        var butter = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = "Масло",
            Unit = "г",
            StockQuantity = 5000,
            MinStock = 500,
            PricePerUnit = 0.1m,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };
        var sugar = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = "Цукор",
            Unit = "г",
            StockQuantity = 8000,
            MinStock = 800,
            PricePerUnit = 0.08m,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };
        var yeast = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = "Дріжджі",
            Unit = "г",
            StockQuantity = 2000,
            MinStock = 200,
            PricePerUnit = 0.2m,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };
        await db.Ingredients.AddRangeAsync(flour, butter, sugar, yeast);
        var croissant = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Круасан",
            Price = 35m,
            PrepTimeMinutes = 20,
            IsAvailable = true,
            IsArchived = false,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };
        var bun = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Булочка",
            Price = 25m,
            PrepTimeMinutes = 15,
            IsAvailable = true,
            IsArchived = false,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };
        await db.Products.AddRangeAsync(croissant, bun);
        await db.ProductIngredients.AddRangeAsync(
            new ProductIngredient
            {
                ProductId = croissant.Id,
                IngredientId = flour.Id,
                Quantity = 200m,
            },
            new ProductIngredient
            {
                ProductId = croissant.Id,
                IngredientId = butter.Id,
                Quantity = 50m,
            },
            new ProductIngredient
            {
                ProductId = bun.Id,
                IngredientId = flour.Id,
                Quantity = 150m,
            },
            new ProductIngredient
            {
                ProductId = bun.Id,
                IngredientId = yeast.Id,
                Quantity = 5m,
            }
        );
        await db.PromoCodes.AddAsync(
            new PromoCode
            {
                Id = Guid.NewGuid(),
                Code = "SAVE10",
                DiscountPercent = 10m,
                ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow),
                ValidTo = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
                MaxUses = 100,
                CurrentUses = 0,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow,
            }
        );
        await db.SaveChangesAsync();
    }
}
