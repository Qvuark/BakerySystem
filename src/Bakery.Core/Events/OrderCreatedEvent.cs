namespace Bakery.Core.Events;

public class OrderCreatedEvent
{
    public Guid OrderId { get; set; }
    public string CustomerName { get; set; } = default!;
    public string CustomerPhone { get; set; } = default!;
    public decimal FinalPrice { get; set; }
    public DateTimeOffset EstimatedReadyAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public List<OrderItemEventDto> Items { get; set; } = [];
}
public class OrderItemEventDto
{
    public string ProductName { get; set; } = default!;
    public int Quantity { get; set; }
    public decimal PriceAtOrder { get; set; }
}