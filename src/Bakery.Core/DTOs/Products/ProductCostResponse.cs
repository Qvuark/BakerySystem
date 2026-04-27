namespace Bakery.Core.DTOs.Products;

public class ProductCostResponse
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public decimal CostPrice { get; set; }
    public List<CostItemDto> Items { get; set; } = [];
}

public class CostItemDto
{
    public string IngredientName { get; set; } = default!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = default!;
    public decimal PricePerUnit { get; set; }
    public decimal TotalCost { get; set; }
}
