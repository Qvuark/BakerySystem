namespace Bakery.Core.Entities;

using Bakery.Core.Enums;

public class InventoryAuditLog
{
    public Guid Id { get; set; }
    public Guid IngredientId { get; set; }
    public AuditOperation Operation { get; set; }
    public decimal QuantityDelta { get; set; }
    public decimal StockBefore { get; set; }
    public decimal StockAfter { get; set; }
    public Guid? OrderId { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Ingredient Ingredient { get; set; } = default!;
    public Order? Order { get; set; }
}
