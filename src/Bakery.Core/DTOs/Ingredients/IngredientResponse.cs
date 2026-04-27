namespace Bakery.Core.DTOs.Ingredients;

public class IngredientResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Unit { get; set; } = default!;
    public decimal StockQuantity { get; set; }
    public decimal MinStock { get; set; }
    public decimal PricePerUnit { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
