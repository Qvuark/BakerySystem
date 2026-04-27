namespace Bakery.Core.DTOs.Products;

using System.ComponentModel.DataAnnotations;

public class CreateProductRequest
{
    [Required]
    public required string Name { get; set; }
    public string? Description { get; set; }

    [Required]
    [Range(0.01, 1000)]
    public decimal Price { get; set; }

    [Required]
    [Range(1, 180)]
    public int PrepTimeMinutes { get; set; }
    public bool IsAvailable { get; set; } = true;
}
