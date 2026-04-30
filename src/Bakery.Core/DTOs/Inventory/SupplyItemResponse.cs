namespace Bakery.Core.DTOs.Inventory;

public class SupplyItemResponse
{
    public Guid IngredientId { get; set; }
    public string Name { get; set; } = default!;
    public decimal StockBefore { get; set; }
    public decimal StockAfter { get; set; }
}