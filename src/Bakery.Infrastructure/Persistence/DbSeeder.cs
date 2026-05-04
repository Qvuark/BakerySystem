namespace Bakery.Infrastructure.Persistence;

using Bakery.Core.Entities;
using Microsoft.EntityFrameworkCore;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Ingredients.AnyAsync())
            return;

        var flour    = Ingredient("Борошно",    "г",   10000, 1000, 0.05m);
        var butter   = Ingredient("Масло",      "г",   5000,  500,  0.10m);
        var sugar    = Ingredient("Цукор",      "г",   8000,  800,  0.08m);
        var yeast    = Ingredient("Дріжджі",    "г",   2000,  200,  0.20m);
        var eggs     = Ingredient("Яйця",       "шт",  200,   20,   3.50m);
        var cream    = Ingredient("Вершки",     "мл",  5000,  500,  0.12m);
        var chocolate= Ingredient("Шоколад",    "г",   3000,  300,  0.30m);
        var cinnamon = Ingredient("Кориця",     "г",   500,   50,   0.50m);
        var honey    = Ingredient("Мед",        "г",   2000,  200,  0.25m);
        var cheese   = Ingredient("Вершковий сир","г", 4000,  400,  0.20m);
        var almonds  = Ingredient("Мигдальне борошно","г",1000,100, 0.80m);
        var cocoa    = Ingredient("Какао",      "г",   1000,  100,  0.40m);

        await db.Ingredients.AddRangeAsync(flour, butter, sugar, yeast, eggs,
            cream, chocolate, cinnamon, honey, cheese, almonds, cocoa);

        var croissant = Product(
            "Круасан з маслом",
            "Хрустка листкова випічка з вершковим маслом. Ідеальний до ранкової кави.",
            45m, 20,
            "https://images.unsplash.com/photo-1555507036-ab1f4038808a?w=400&h=400&fit=crop&auto=format&q=80");

        var cinnamonRoll = Product(
            "Булочка з корицею",
            "М'яка булочка з ароматною корицею та цукровою глазур'ю. Свіжа з печі.",
            55m, 25,
            "https://images.unsplash.com/photo-1509365465985-25d11c17e812?w=400&h=400&fit=crop&auto=format&q=80");

        var sourdough = Product(
            "Хліб на заквасці",
            "Традиційний хліб на живій заквасці з хрусткою скоринкою та м'якою серединкою.",
            120m, 60,
            "https://images.unsplash.com/photo-1586444248902-2f64eddc13df?w=400&h=400&fit=crop&auto=format&q=80");

        var cheesecake = Product(
            "Чізкейк Нью-Йорк",
            "Класичний американський чізкейк з вершковим сиром на пісочній основі.",
            95m, 15,
            "https://images.unsplash.com/photo-1565958011703-44f9829ba187?w=400&h=400&fit=crop&auto=format&q=80");

        var eclair = Product(
            "Шоколадний еклер",
            "Повітряне заварне тісто з шоколадним кремом та глазур'ю. Не можна встояти.",
            65m, 20,
            "https://images.unsplash.com/photo-1488477181946-6428a0291777?w=400&h=400&fit=crop&auto=format&q=80");

        var macaron = Product(
            "Макарун",
            "Французьке тістечко з хрусткою скоринкою та ніжним кремом всередині.",
            35m, 10,
            "https://images.unsplash.com/photo-1569864358642-9d1684040f43?w=400&h=400&fit=crop&auto=format&q=80");

        var honeyCake = Product(
            "Медовик",
            "Традиційний медовий торт з ніжними коржами та вершковим кремом.",
            150m, 20,
            "https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=400&h=400&fit=crop&auto=format&q=80");

        var muffin = Product(
            "Маффін з чорницею",
            "Пухкий маффін з великою кількістю свіжої чорниці. Щоденна свіжа випічка.",
            45m, 15,
            "https://images.unsplash.com/photo-1607958996333-41aef7caefaa?w=400&h=400&fit=crop&auto=format&q=80");

        await db.Products.AddRangeAsync(croissant, cinnamonRoll, sourdough, cheesecake,
            eclair, macaron, honeyCake, muffin);

        await db.ProductIngredients.AddRangeAsync(
            PI(croissant,    flour,    200m), PI(croissant,    butter,  80m),  PI(croissant,  eggs,     1m),
            PI(cinnamonRoll, flour,    180m), PI(cinnamonRoll, butter,  40m),  PI(cinnamonRoll,sugar,  30m), PI(cinnamonRoll, cinnamon, 10m),
            PI(sourdough,    flour,    500m), PI(sourdough,    yeast,   5m),
            PI(cheesecake,   cheese,   250m), PI(cheesecake,   sugar,   60m),  PI(cheesecake, eggs,     2m),  PI(cheesecake,  butter,  50m),
            PI(eclair,       flour,    100m), PI(eclair,       eggs,    3m),   PI(eclair,     butter,  60m),  PI(eclair,      chocolate,80m),
            PI(macaron,      almonds,  80m),  PI(macaron,      sugar,   80m),  PI(macaron,    eggs,     2m),
            PI(honeyCake,    flour,    200m), PI(honeyCake,    honey,   80m),  PI(honeyCake,  eggs,     2m),  PI(honeyCake,   butter,  60m), PI(honeyCake, cream, 150m),
            PI(muffin,       flour,    150m), PI(muffin,       sugar,   60m),  PI(muffin,     eggs,     2m),  PI(muffin,      butter,  40m)
        );

        await db.PromoCodes.AddAsync(new PromoCode
        {
            Id             = Guid.NewGuid(),
            Code           = "SAVE10",
            DiscountPercent= 10m,
            ValidFrom      = DateOnly.FromDateTime(DateTime.UtcNow),
            ValidTo        = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
            MaxUses        = 100,
            CurrentUses    = 0,
            IsActive       = true,
            CreatedAt      = DateTimeOffset.UtcNow,
        });

        await db.SaveChangesAsync();
    }

    private static Ingredient Ingredient(string name, string unit, decimal stock, decimal minStock, decimal price) =>
        new()
        {
            Id            = Guid.NewGuid(),
            Name          = name,
            Unit          = unit,
            StockQuantity = stock,
            MinStock      = minStock,
            PricePerUnit  = price,
            CreatedAt     = DateTimeOffset.UtcNow,
            UpdatedAt     = DateTimeOffset.UtcNow,
        };

    private static Product Product(string name, string description, decimal price, int prepTime, string imageUrl) =>
        new()
        {
            Id             = Guid.NewGuid(),
            Name           = name,
            Description    = description,
            Price          = price,
            PrepTimeMinutes= prepTime,
            IsAvailable    = true,
            IsArchived     = false,
            ImageUrl       = imageUrl,
            CreatedAt      = DateTimeOffset.UtcNow,
            UpdatedAt      = DateTimeOffset.UtcNow,
        };

    private static ProductIngredient PI(Product p, Ingredient i, decimal qty) =>
        new() { ProductId = p.Id, IngredientId = i.Id, Quantity = qty };
}
