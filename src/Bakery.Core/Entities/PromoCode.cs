namespace Bakery.Core.Entities;

public class PromoCode
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public decimal DiscountPercent { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
    public int MaxUses { get; set; }
    public int CurrentUses { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<Order> Orders { get; set; } = [];
}
