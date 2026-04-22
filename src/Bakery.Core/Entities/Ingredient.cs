
namespace Bakery.Core.Entities;

public class Ingredient
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Unit { get; set; } = default!;
    public decimal StockQuantity { get; set; }
    public decimal MinStock { get; set; }
    public decimal PricePerUnit { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    //public ICollection<ProductIngredient> ProductIngredients { get; set; } = [];
    //public ICollection<InventoryAuditLog> InventoryAuditLogs { get; set; } = [];
}
