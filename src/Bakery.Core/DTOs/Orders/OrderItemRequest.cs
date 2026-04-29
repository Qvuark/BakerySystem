using System.ComponentModel.DataAnnotations;

namespace Bakery.Core.DTOs.Orders;

public class OrderItemRequest
{
    public Guid ProductId { get; set; }
    [Required] [Range(1, 100)] public int Quantity { get; set; }
}
