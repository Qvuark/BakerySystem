using Bakery.Core.DTOs.Ingredients;
using Bakery.Core.Entities;
using Bakery.Core.Exceptions;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;

namespace Bakery.Core.Services;

public class IngredientService : IIngredientService
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public IngredientService(IIngredientRepository ingredientRepository, IUnitOfWork unitOfWork)
    {
        _ingredientRepository = ingredientRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<List<IngredientResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var ingredients = await _ingredientRepository.GetAllAsync(ct);
        return ingredients.Select(i => new IngredientResponse
        {
            Id = i.Id,
            Name = i.Name,
            Unit = i.Unit,
            StockQuantity = i.StockQuantity,
            MinStock = i.MinStock,
            PricePerUnit = i.PricePerUnit,
            CreatedAt = i.CreatedAt,
        }).ToList();
    }
    public async Task<IngredientResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var ingredient = await _ingredientRepository.GetByIdAsync(id, ct);
        if (ingredient is null)
            throw new NotFoundException($"Ingredient with ID '{id}' not found.");
        return new IngredientResponse
        {
            Id = ingredient.Id,
            Name = ingredient.Name,
            Unit = ingredient.Unit,
            StockQuantity = ingredient.StockQuantity,
            MinStock = ingredient.MinStock,
            PricePerUnit = ingredient.PricePerUnit,
            CreatedAt = ingredient.CreatedAt,
        };
    }
    public async Task<IngredientResponse> CreateAsync(CreateIngredientRequest request, CancellationToken ct = default)
    {
        if(await _ingredientRepository.ExistsByNameAsync(request.Name, ct))
            throw new DuplicateException($"Ingredient with name '{request.Name}' already exists.");
        var ingredient = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Unit = request.Unit,
            StockQuantity = request.StockQuantity,
            MinStock = request.MinStock,
            PricePerUnit = request.PricePerUnit,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };
        await _ingredientRepository.AddAsync(ingredient, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return new IngredientResponse
        {
            Id = ingredient.Id,
            Name = ingredient.Name,
            Unit = ingredient.Unit,
            StockQuantity = ingredient.StockQuantity,
            MinStock = ingredient.MinStock,
            PricePerUnit = ingredient.PricePerUnit,
            CreatedAt = ingredient.CreatedAt,
        };
    }
    public async Task<IngredientResponse> UpdateAsync(Guid id, UpdateIngredientRequest request, CancellationToken ct = default)
    {
        var existingIngredient = await _ingredientRepository.GetByIdAsync(id, ct);
        if(existingIngredient is null)
            throw new NotFoundException($"Ingredient with ID '{id}' not found.");
        existingIngredient.Name = request.Name;
        existingIngredient.Unit = request.Unit;
        existingIngredient.StockQuantity = request.StockQuantity;
        existingIngredient.MinStock = request.MinStock;
        existingIngredient.PricePerUnit = request.PricePerUnit;
        await _unitOfWork.SaveChangesAsync(ct);
        return new IngredientResponse
        {
            Id = existingIngredient.Id,
            Name = existingIngredient.Name,
            Unit = existingIngredient.Unit,
            StockQuantity = existingIngredient.StockQuantity,
            MinStock = existingIngredient.MinStock,
            PricePerUnit = existingIngredient.PricePerUnit,
            CreatedAt = existingIngredient.CreatedAt,
        };
    }
}