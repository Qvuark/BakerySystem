using System.ComponentModel.DataAnnotations;

namespace Bakery.Core.DTOs.Orders;

public class PlaceOrderRequest
{
    [Required] [StringLength(50)] public string CustomerName { get; set; } = default!;
    [Required] [Phone] public string CustomerPhone { get; set; } = default!;
    public string? PromoCode { get; set; }
    [EmailAddress] public string? CustomerEmail { get; set; }
    [Required] public List<OrderItemRequest> Items { get; set; } = [];
}