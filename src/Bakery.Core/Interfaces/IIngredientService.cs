using Bakery.Core.DTOs.Ingredients;

namespace Bakery.Core.Interfaces;

public interface IIngredientService
{
    Task<List<IngredientResponse>> GetAllAsync(CancellationToken ct = default);
    Task<IngredientResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IngredientResponse> CreateAsync(CreateIngredientRequest request, CancellationToken ct = default);
    Task<IngredientResponse> UpdateAsync(Guid id, UpdateIngredientRequest request, CancellationToken ct = default);
}
