namespace Bakery.Core.DTOs.Orders;

public class StockDeficit
{
    public Guid IngredientId { get; set; }
    public string IngredientName { get; set; } = default!;
    public decimal Required { get; set; }
    public decimal Available { get; set; }
}