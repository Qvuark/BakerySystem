using Bakery.Core.Entities;

namespace Bakery.Core.Interfaces.Repositories;

public interface IIngredientRepository
{
    Task<List<Ingredient>> GetAllAsync(CancellationToken ct = default);
    Task<Ingredient?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Ingredient>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
    Task AddAsync(Ingredient ingredient, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
    Task<List<Ingredient>> GetLowStockAsync(CancellationToken ct = default);
}
