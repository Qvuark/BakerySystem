using Bakery.Core.DTOs.Ingredients;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;
namespace Bakery.Core.Services;

public class InventoryService(IIngredientRepository ingredientRepository) : IInventoryService
{
    public async Task<List<IngredientResponse>> GetLowStockAsync(CancellationToken ct = default)
    {
        var ingredients = await ingredientRepository.GetLowStockAsync(ct);
        return ingredients.Select(i => new IngredientResponse
        {
            Id = i.Id,
            Name = i.Name,
            StockQuantity = i.StockQuantity,
            MinStock = i.MinStock,
            PricePerUnit = i.PricePerUnit,
            Unit = i.Unit
        }).ToList();
    }
}