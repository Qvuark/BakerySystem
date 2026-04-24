using Bakery.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bakery.Infrastructure.Persistance.Configurations;

public class PromoCodeConfiguration : IEntityTypeConfiguration<PromoCode>
{
    public void Configure(EntityTypeBuilder<PromoCode> builder)
    {
        builder.HasKey(p=>p.Id);
        builder.Property(p=>p.Code).IsRequired().HasMaxLength(50);
        builder.HasIndex(p=>p.Code).IsUnique();
        builder.Property(p=>p.DiscountPercent).HasPrecision(10,2).IsRequired();
        builder.Property(p=>p.ValidFrom).IsRequired();
        builder.Property(p=>p.ValidTo).IsRequired();
        builder.Property(p=>p.MaxUses).IsRequired();
        builder.Property(p=>p.CurrentUses).IsRequired();
        builder.Property(p=>p.IsActive).IsRequired();
        builder.Property(p=>p.CreatedAt).IsRequired();
    }
}