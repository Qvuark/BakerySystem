using Bakery.Core.DTOs.PromoCodes;
namespace Bakery.Core.Interfaces;

public interface IPromoCodeService
{
    Task<PromoValidationResult> ValidateAsync(string code, CancellationToken ct = default);
    Task<List<PromoCodeResponse>> GetAllAsync(CancellationToken ct);
    Task<PromoCodeResponse> CreateAsync(CreatePromoCodeRequest request,CancellationToken ct = default);
    Task DeleteAsync(Guid id,CancellationToken ct = default);
}