using Bakery.Core.DTOs.Products;

namespace Bakery.Core.Interfaces;

public interface IProductService
{
    Task<List<ProductResponse>> GetAllAsync(bool? isAvailable, CancellationToken ct = default);
    Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
    Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request,CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<ProductCostResponse> GetCostAsync(Guid id, CancellationToken ct = default);
    Task<List<RecipeItemResponse>> GetRecipeAsync(Guid productId, CancellationToken ct = default);          
    Task<List<RecipeItemResponse>> UpsertRecipeItemAsync(Guid productId, AddRecipeItemRequest request, CancellationToken ct = default);
    Task DeleteRecipeItemAsync(Guid productId, Guid ingredientId, CancellationToken ct = default);
    Task<ProductResponse> UpdateImageUrlAsync(Guid id, string imageUrl, CancellationToken ct = default);
}
