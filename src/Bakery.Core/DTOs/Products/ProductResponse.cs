namespace Bakery.Core.DTOs.Products;

public class ProductResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int PrepTimeMinutes { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsArchived { get; set; }
    public string? ImageUrl { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
