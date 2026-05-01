namespace Bakery.Core.DTOs.PromoCodes;

public class PromoValidationResult
{
    public bool IsValid { get; set; }
    public decimal? DiscountPercent { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}