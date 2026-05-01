using Bakery.Core.Entities;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Infrastructure.Repositories;

public class PromoCodeRepository(AppDbContext context) : IPromoCodeRepository
{
    public async Task<PromoCode?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        await context.PromoCodes.FirstOrDefaultAsync(p => p.Code.ToLower() == code.ToLower(), ct);
    public async Task<PromoCode?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.PromoCodes.FirstOrDefaultAsync(p => p.Id == id, ct);
    public async Task AddAsync(PromoCode promoCode, CancellationToken ct = default) =>
        await context.PromoCodes.AddAsync(promoCode, ct);
    public void Delete(PromoCode promoCode) => context.PromoCodes.Remove(promoCode);
    public async Task<bool> IsCodeUniqueAsync(string code, CancellationToken ct = default) =>
        !await context.PromoCodes.AnyAsync(p => p.Code.ToLower() == code.ToLower(), ct);
    public async Task<List<PromoCode>> GetAllAsync(CancellationToken ct = default) =>
        await context.PromoCodes.ToListAsync(ct);
}