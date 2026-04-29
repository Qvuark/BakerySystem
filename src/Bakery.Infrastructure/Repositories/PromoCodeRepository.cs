using Bakery.Core.Entities;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Infrastructure.Repositories;

public class PromoCodeRepository : IPromoCodeRepository
{
    private readonly AppDbContext _context;

    public PromoCodeRepository(AppDbContext context) => _context = context;

    public async Task<PromoCode?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        await _context.PromoCodes.FirstOrDefaultAsync(p => p.Code.ToLower() == code.ToLower(), ct);
}