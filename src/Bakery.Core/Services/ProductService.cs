using Bakery.Core.DTOs.Products;
using Bakery.Core.Entities;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;

namespace Bakery.Core.Services;

using Bakery.Core.Exceptions;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork, IIngredientRepository ingredientRepository)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _ingredientRepository = ingredientRepository;
    }

    public async Task<List<ProductResponse>> GetAllAsync(bool? isAvailable, CancellationToken ct = default)
    {
        var products = await _productRepository.GetAllAsync(isAvailable, ct);
        return products.Select(p => new ProductResponse
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            PrepTimeMinutes = p.PrepTimeMinutes,
            IsAvailable = p.IsAvailable,
            IsArchived = p.IsArchived,
            ImageUrl = p.ImageUrl,
            CreatedAt = p.CreatedAt,
        }).ToList();
    }

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(id, ct);
        if (product is null)
            throw new NotFoundException($"Product {id} not found");
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            PrepTimeMinutes = product.PrepTimeMinutes,
            IsAvailable = product.IsAvailable,
            IsArchived = product.IsArchived,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt,
        };
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            PrepTimeMinutes = request.PrepTimeMinutes,
            IsAvailable = request.IsAvailable,
            IsArchived = false,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };
        await _productRepository.AddAsync(product, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            PrepTimeMinutes = product.PrepTimeMinutes,
            IsAvailable = product.IsAvailable,
            IsArchived = product.IsArchived,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt,
        };
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(id, ct);
        if (product is null)
            throw new NotFoundException($"Product {id} not found");
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.PrepTimeMinutes = request.PrepTimeMinutes;
        product.IsAvailable = request.IsAvailable;
        await _unitOfWork.SaveChangesAsync(ct);
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            PrepTimeMinutes = product.PrepTimeMinutes,
            IsAvailable = product.IsAvailable,
            IsArchived = product.IsArchived,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt,
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(id, ct);
        if (product is null)
            throw new NotFoundException($"Product {id} not found");
        product.IsArchived = true;
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ProductCostResponse> GetCostAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdWithRecipeAsync(id, ct);
        if (product is null)
            throw new NotFoundException($"Product {id} not found");
        if (product.ProductIngredients.Count == 0)
            throw new InvalidOperationException($"Product {id} has no ingredients");
        return new ProductCostResponse
        {
            ProductId = product.Id,
            ProductName = product.Name,
            CostPrice = product.ProductIngredients.Sum(pi =>
                pi.Quantity * pi.Ingredient.PricePerUnit
            ),
            Items = product.ProductIngredients.Select(pi => new CostItemDto
            {
                IngredientName = pi.Ingredient.Name,
                Quantity = pi.Quantity,
                Unit = pi.Ingredient.Unit,
                PricePerUnit = pi.Ingredient.PricePerUnit,
                TotalCost = pi.Quantity * pi.Ingredient.PricePerUnit,
            }).ToList(),
        };
    }

    public async Task<List<RecipeItemResponse>> GetRecipeAsync(Guid productId, CancellationToken ct = default) 
    {
        var product = await _productRepository.GetByIdWithRecipeAsync(productId, ct);
        if (product is null)
            throw new NotFoundException($"Product {productId} not found");
        return product.ProductIngredients.Select(pi => new RecipeItemResponse
        {
            IngredientId = pi.IngredientId,
            IngredientName = pi.Ingredient.Name,
            Quantity = pi.Quantity,
            Unit = pi.Ingredient.Unit,
        }).ToList();
    }

    public async Task<List<RecipeItemResponse>> UpsertRecipeItemAsync(Guid productId, AddRecipeItemRequest request, CancellationToken ct = default) 
    {
        var product = await _productRepository.GetByIdWithRecipeAsync(productId, ct);
        if (product is null)
            throw new NotFoundException($"Product {productId} not found");
        var ingredient = await _ingredientRepository.GetByIdAsync(request.IngredientId, ct);
        if (ingredient is null)
            throw new NotFoundException($"Ingredient {request.IngredientId} not found");
        var existing = product.ProductIngredients.FirstOrDefault(pi => pi.IngredientId == request.IngredientId);
        if (existing is not null)
            existing.Quantity = request.Quantity;
        else
        {
            product.ProductIngredients.Add(new ProductIngredient
            {
                ProductId = productId,
                IngredientId = request.IngredientId,
                Quantity = request.Quantity,
            });
        }
        await _unitOfWork.SaveChangesAsync(ct);
        return product.ProductIngredients.Select(pi=> new RecipeItemResponse
        {
            IngredientId = pi.IngredientId,
            IngredientName = pi.Ingredient.Name,
            Quantity = pi.Quantity,
            Unit = pi.Ingredient.Unit,
        }).ToList();
    }

    public async Task DeleteRecipeItemAsync(Guid productId, Guid ingredientId, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdWithRecipeAsync(productId, ct);
        if (product is null)
            throw new NotFoundException($"Product {productId} not found");
        var existing = product.ProductIngredients.FirstOrDefault(pi => pi.IngredientId == ingredientId);
        if (existing is null)
            throw new NotFoundException($"Ingredient {ingredientId} not found");
        _productRepository.RemoveRecipeItem(existing);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ProductResponse> UpdateImageUrlAsync(Guid id, string imageUrl, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(id, ct);
        if (product is null)
            throw new NotFoundException($"Product {id} not found");
        product.ImageUrl = imageUrl;
        product.UpdatedAt = DateTimeOffset.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            PrepTimeMinutes = product.PrepTimeMinutes,
            IsAvailable = product.IsAvailable,
            IsArchived = product.IsArchived,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt,
        };
    }
}
