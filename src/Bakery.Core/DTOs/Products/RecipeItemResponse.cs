namespace Bakery.Core.DTOs.Products;

public class RecipeItemResponse
{
    public Guid IngredientId { get; set; }
    public string IngredientName { get; set; } = default!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = default!;
}