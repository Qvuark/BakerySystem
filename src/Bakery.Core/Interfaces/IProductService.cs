using Bakery.Core.DTOs.Products;

namespace Bakery.Core.Interfaces;

public interface IProductService
{
    Task<List<ProductResponse>> GetAllAsync(bool? isAvailable, CancellationToken ct = default);
    Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
    Task<ProductResponse> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken ct = default
    );
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<ProductCostResponse> GetCostAsync(Guid id, CancellationToken ct = default);
}
