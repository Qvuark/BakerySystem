using Bakery.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bakery.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).HasMaxLength(255).IsRequired();
        builder.Property(p => p.Price).HasPrecision(10, 2).IsRequired();
        builder.Property(p => p.IsArchived).HasDefaultValue(false);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_products_price", "price > 0");
            t.HasCheckConstraint("CK_products_prep_time", "prep_time_minutes > 0");
        });
        
        builder.HasMany(p => p.ProductIngredients)
               .WithOne(pi => pi.Product)
               .HasForeignKey(pi => pi.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
