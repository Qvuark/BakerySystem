using Bakery.Core.DTOs.Ingredients;

namespace Bakery.Core.Interfaces;

public interface IInventoryService
{
    Task<List<IngredientResponse>> GetLowStockAsync(CancellationToken ct = default);
}