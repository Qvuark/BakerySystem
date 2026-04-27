namespace Bakery.Core.Entities;

public class ProductIngredient
{
    public Guid ProductId { get; set; }
    public Guid IngredientId { get; set; }
    public decimal Quantity { get; set; }

    public Product Product { get; set; } = default!;
    public Ingredient Ingredient { get; set; } = default!;
}
