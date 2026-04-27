namespace Bakery.Infrastructure.Persistence.Configurations;

using Bakery.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class InventoryAuditLogConfiguration : IEntityTypeConfiguration<InventoryAuditLog>
{
    public void Configure(EntityTypeBuilder<InventoryAuditLog> builder)
    {
        builder.HasKey(ial => ial.Id);

        builder
            .Property(ial => ial.Operation)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(ial => ial.QuantityDelta).HasPrecision(10, 3).IsRequired();
        builder.Property(ial => ial.StockBefore).HasPrecision(10, 3).IsRequired();
        builder.Property(ial => ial.StockAfter).HasPrecision(10, 3).IsRequired();
        builder.Property(ial => ial.Note).HasMaxLength(500);
        builder.Property(ial => ial.CreatedAt).IsRequired();
        builder
            .HasOne(ial => ial.Order)
            .WithMany(o => o.AuditLogs)
            .HasForeignKey(ial => ial.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(ial => ial.IngredientId).HasDatabaseName("idx_audit_ingredient");
        builder.HasIndex(ial => ial.OrderId).HasDatabaseName("idx_audit_order");
        builder.HasIndex(ial => ial.CreatedAt).HasDatabaseName("idx_audit_created");
    }
}
