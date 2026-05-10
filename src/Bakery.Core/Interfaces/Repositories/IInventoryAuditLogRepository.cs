using Bakery.Core.Entities;
using Bakery.Core.DTOs;
using Bakery.Core.DTOs.Inventory;

namespace Bakery.Core.Interfaces.Repositories;

public interface IInventoryAuditLogRepository
{
    Task AddRangeAsync(IEnumerable<InventoryAuditLog> logs, CancellationToken ct = default);
    Task<PagedResult<InventoryAuditLog>> GetFilteredAsync(AuditLogFilter filter, CancellationToken ct = default);
}