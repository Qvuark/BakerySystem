using Bakery.Core.Entities;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Infrastructure.Repositories;

public class IngredientRepository : IIngredientRepository
{
    private readonly AppDbContext _context;

    public IngredientRepository(AppDbContext context) => _context = context;

    public async Task<List<Ingredient>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Ingredients.ToListAsync(ct);
    }

    public async Task<Ingredient?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == id, ct);
    }
    public async Task<List<Ingredient>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        return await _context.Ingredients.Where(i => ids.Contains(i.Id)).ToListAsync(ct);
    }
    public async Task AddAsync(Ingredient ingredient, CancellationToken ct = default)
    {
        await _context.Ingredients.AddAsync(ingredient, ct);
    }
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
    {
        return await _context.Ingredients.AnyAsync(i => i.Name == name, ct);
    }
    public async Task<List<Ingredient>> GetLowStockAsync(CancellationToken ct = default)
    {
        return await _context.Ingredients
            .Where(i => i.StockQuantity < i.MinStock)
            .ToListAsync(ct);
    }
}
