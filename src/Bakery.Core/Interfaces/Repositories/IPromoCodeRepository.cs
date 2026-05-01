using Bakery.Core.Entities;

namespace Bakery.Core.Interfaces.Repositories;

public interface IPromoCodeRepository
{
    Task<PromoCode?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<PromoCode?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(PromoCode promoCode, CancellationToken ct = default);
    void Delete(PromoCode promoCode);
    Task<bool> IsCodeUniqueAsync(string code, CancellationToken ct = default);
    Task<List<PromoCode>> GetAllAsync(CancellationToken ct = default);
}