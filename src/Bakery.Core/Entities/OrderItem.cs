namespace Bakery.Core.Entities;

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal PriceAtOrder { get; set; }

    public Order Order { get; set; } = default!;
    public Product Product { get; set; } = default!;
}
