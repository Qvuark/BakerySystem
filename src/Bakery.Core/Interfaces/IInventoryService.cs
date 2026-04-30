using Bakery.Core.DTOs.Ingredients;
using Bakery.Core.DTOs.Inventory;
using Bakery.Core.DTOs.Products;

namespace Bakery.Core.Interfaces;

public interface IInventoryService
{
    Task<List<IngredientResponse>> GetLowStockAsync(CancellationToken ct = default);
    Task RecalculateAvailabilityAsync(IEnumerable<Guid> ingredientIds, CancellationToken ct = default);
    Task<SupplyResponse> SupplyAsync(SupplyRequest request, CancellationToken ct = default);
    Task<List<AuditLogResponse>> GetAuditLogAsync(AuditLogFilter filter, CancellationToken ct = default);
}