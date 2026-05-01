using System.ComponentModel.DataAnnotations;

namespace Bakery.Core.DTOs.PromoCodes;

public class CreatePromoCodeRequest
{
    [Required] public string Code { get; set; } = default!;
    [Required] [Range(1, 100)] public decimal DiscountPercent { get; set; }
    [Required] public DateOnly ValidFrom { get; set; }
    [Required] public DateOnly ValidTo { get; set; }
    [Required] [Range(1, 100000)] public int MaxUses { get; set; }
}