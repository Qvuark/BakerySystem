namespace Bakery.Core.Entities;

using Bakery.Core.Enums;

public class Order
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = default!;
    public string CustomerPhone { get; set; } = default!;
    public OrderStatus Status { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalPrice { get; set; }
    public Guid? PromoCodeId { get; set; }
    public string? CustomerEmail { get; set; }
    public DateTimeOffset EstimatedReadyAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public PromoCode? PromoCode { get; set; }
    public ICollection<OrderItem> Items { get; set; } = [];
    public ICollection<InventoryAuditLog> AuditLogs { get; set; } = [];
}
