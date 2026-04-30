using System.ComponentModel.DataAnnotations;

namespace Bakery.Core.DTOs.Inventory;

public class SupplyItemRequest
{
    public Guid IngredientId { get; set; }
    [Required] [Range(0.01, 100000)] public decimal Quantity { get; set; }
    public string? Note { get; set; }
}