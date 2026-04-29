using Bakery.Core.Entities;

namespace Bakery.Core.Interfaces.Repositories;

public interface IPromoCodeRepository
{
    Task<PromoCode?> GetByCodeAsync(string code, CancellationToken ct = default);
}