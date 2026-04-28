using System.ComponentModel.DataAnnotations;
namespace Bakery.Core.DTOs.Products;

public class AddRecipeItemRequest
{
    [Required] public Guid IngredientId { get; set; }

    [Required] [Range(0.001, 1000)] public decimal Quantity { get; set; }
}