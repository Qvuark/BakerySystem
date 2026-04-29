namespace Bakery.Core.DTOs.Orders;

public class OrderItemResponse
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public int Quantity { get; set; }
    public decimal PriceAtOrder { get; set; }
    public decimal Subtotal => Quantity * PriceAtOrder;
}