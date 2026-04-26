namespace Bakery.Infrastructure.Persistence.Configurations;

using Bakery.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductIngredientConfiguration : IEntityTypeConfiguration<ProductIngredient>
{
    public void Configure(EntityTypeBuilder<ProductIngredient> builder)
    {
        builder.HasKey(pi => new { pi.ProductId, pi.IngredientId });

        builder.Property(pi => pi.Quantity).HasPrecision(10, 3).IsRequired();
        
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_product_ingredients_quantity", "quantity > 0");
        });
    }
}