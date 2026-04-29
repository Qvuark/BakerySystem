namespace Bakery.Core.DTOs.Orders;

public class OrderResponse
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = default!;
    public string CustomerPhone { get; set; } = default!;
    public string? CustomerEmail { get; set; }
    public string Status { get; set; } = default!;
    public string? PromoCode { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalPrice { get; set; }
    public DateTimeOffset EstimatedReadyAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public List<OrderItemResponse> Items { get; set; } = [];

}