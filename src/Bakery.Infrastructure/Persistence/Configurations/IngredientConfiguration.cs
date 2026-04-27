namespace Bakery.Infrastructure.Persistence.Configurations;

using Bakery.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.HasKey(i => i.Id);
        builder.HasIndex(i => i.Name).IsUnique();
        builder.Property(i => i.Name).HasMaxLength(255).IsRequired();
        builder.Property(i => i.Unit).HasMaxLength(50).IsRequired();

        builder.Property(i => i.StockQuantity).HasPrecision(10, 3).IsRequired();
        builder.Property(i => i.MinStock).HasPrecision(10, 3).IsRequired();
        builder.Property(i => i.PricePerUnit).HasPrecision(10, 4).IsRequired();
        builder.Property(i => i.CreatedAt).IsRequired();
        builder.Property(i => i.UpdatedAt).IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_ingredients_stock_quantity", "stock_quantity >= 0");
            t.HasCheckConstraint("CK_ingredients_min_stock", "min_stock >= 0");
            t.HasCheckConstraint("CK_ingredients_price_per_unit", "price_per_unit >= 0");
        });

        builder
            .HasMany(i => i.ProductIngredients)
            .WithOne(pi => pi.Ingredient)
            .HasForeignKey(pi => pi.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(i => i.InventoryAuditLogs)
            .WithOne(ial => ial.Ingredient)
            .HasForeignKey(ial => ial.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
