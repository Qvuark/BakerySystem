using Bakery.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bakery.Infrastructure.Persistence.Configurations;

public class PromoCodeConfiguration : IEntityTypeConfiguration<PromoCode>
{
    public void Configure(EntityTypeBuilder<PromoCode> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Code).IsRequired().HasMaxLength(50);
        builder.HasIndex(p => p.Code).IsUnique();
        builder.Property(p => p.DiscountPercent).HasPrecision(5, 2).IsRequired();
        builder.Property(p => p.ValidFrom).IsRequired();
        builder.Property(p => p.ValidTo).IsRequired();
        builder.Property(p => p.MaxUses).IsRequired();
        builder.Property(p => p.CurrentUses).IsRequired().HasDefaultValue(0);
        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.CreatedAt).IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_promocodes_discount",
                "discount_percent >= 1 AND discount_percent <= 100"
            );
            t.HasCheckConstraint(
                "CK_promocodes_uses",
                "current_uses >= 0 AND max_uses >= 0 AND current_uses <= max_uses"
            );
            t.HasCheckConstraint("CK_promocodes_dates", "valid_to >= valid_from");
        });
    }
}
