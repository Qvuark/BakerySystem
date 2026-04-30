using System.ComponentModel.DataAnnotations;
namespace Bakery.Core.DTOs.Inventory;

public class SupplyRequest
{
    [Required] [MinLength(1)] public List<SupplyItemRequest> Items { get; set; } = [];
}