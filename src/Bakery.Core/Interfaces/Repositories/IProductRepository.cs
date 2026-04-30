using System.Reflection.Metadata;
using Bakery.Core.Entities;

namespace Bakery.Core.Interfaces.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(bool? isAvailable, CancellationToken ct = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
    Task<Product?> GetByIdWithRecipeAsync(Guid id, CancellationToken ct = default);
    void RemoveRecipeItem(ProductIngredient item);
    Task<List<Product>> GetWithRecipesByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
    Task<List<Product>> GetByIngredientIdsWithRecipesAsync(IEnumerable<Guid> ingredientIds, CancellationToken ct = default);
}
