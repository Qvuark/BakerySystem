using System.ComponentModel.DataAnnotations;

namespace Bakery.Core.DTOs.Ingredients;

public class UpdateIngredientRequest
{
    [Required]
    public required string Name { get; set; }

    [Required]
    public required string Unit { get; set; }

    [Required]
    [Range(0.01, 1000)]
    public decimal StockQuantity { get; set; }

    [Required]
    [Range(0, 1000)]
    public decimal MinStock { get; set; }

    [Required]
    [Range(0.01, 1000)]
    public decimal PricePerUnit { get; set; }
}
