using Bakery.Core.Entities;
using Bakery.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bakery.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.CustomerName).HasMaxLength(255).IsRequired();
        builder.Property(o => o.CustomerPhone).HasMaxLength(20).IsRequired();
        builder.Property(o => o.TotalPrice).HasPrecision(10, 2).IsRequired();

        builder
            .Property(o => o.Status)
            .HasDefaultValue(OrderStatus.New)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();
        builder
            .Property(o => o.DiscountAmount)
            .HasDefaultValue(0m)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(o => o.FinalPrice).HasPrecision(10, 2).IsRequired();
        builder.Property(o => o.PromoCodeId).IsRequired(false);
        builder.Property(o => o.EstimatedReadyAt).IsRequired();
        builder.Property(o => o.CreatedAt).IsRequired();
        builder.Property(o => o.UpdatedAt).IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_orders_prices",
                "total_price > 0 AND discount_amount >= 0 AND final_price > 0 "
            );
            t.HasCheckConstraint("CK_orders_estimated_ready", "estimated_ready_at >= created_at");
        });

        builder
            .HasOne(o => o.PromoCode)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.PromoCodeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(o => o.Status).HasDatabaseName("idx_orders_status");
        builder.HasIndex(o => o.CustomerPhone).HasDatabaseName("idx_orders_customer_phone");
        builder.HasIndex(o => o.CreatedAt).HasDatabaseName("idx_orders_created_at");
    }
}
