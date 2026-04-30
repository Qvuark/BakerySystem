using Bakery.Core.Entities;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context) => _context = context;

    public async Task<List<Product>> GetAllAsync(bool? isAvailable, CancellationToken ct = default)
    {
        IQueryable<Product> query = _context.Products.Where(p => !p.IsArchived);
        if (isAvailable.HasValue)
            query = query.Where(p => p.IsAvailable == isAvailable.Value);
        return await query.ToListAsync(ct);
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Products.FirstOrDefaultAsync(p => p.Id == id && !p.IsArchived, ct);
    }

    public async Task AddAsync(Product product, CancellationToken ct = default)
    {
        await _context.Products.AddAsync(product, ct);
    }

    public async Task<Product?> GetByIdWithRecipeAsync(Guid id, CancellationToken ct = default)
    {
        return await _context
            .Products.Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsArchived, ct);
    }
    public void RemoveRecipeItem(ProductIngredient item) => _context.Remove(item);

    public async Task<List<Product>> GetWithRecipesByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        return await _context.Products.Where(p=>ids.Contains(p.Id))
            .Include(p=>p.ProductIngredients)
                .ThenInclude(pi=>pi.Ingredient)
            .ToListAsync(ct);
    }
    public async Task<List<Product>> GetByIngredientIdsWithRecipesAsync(IEnumerable<Guid> ingredientsIds, CancellationToken ct = default)
    {
        return await _context.Products
            .Where(p=>p.ProductIngredients
                .Any(pi=>ingredientsIds.Contains(pi.IngredientId)))
            .Include(p=>p.ProductIngredients)
                .ThenInclude(pi=>pi.Ingredient)
            .ToListAsync(ct);
    }
}
