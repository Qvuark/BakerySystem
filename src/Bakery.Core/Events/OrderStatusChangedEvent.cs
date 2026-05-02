namespace Bakery.Core.Events;

public class OrderStatusChangedEvent
{
    public Guid OrderId { get; set; }
    public string OldStatus { get; set; } = default!;
    public string NewStatus { get; set; } = default!;
    public DateTimeOffset UpdatedAt { get; set; }
}