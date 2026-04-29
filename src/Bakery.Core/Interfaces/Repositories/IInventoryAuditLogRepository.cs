using Bakery.Core.Entities;

namespace Bakery.Core.Interfaces.Repositories;

public interface IInventoryAuditLogRepository
{
    Task AddRangeAsync(IEnumerable<InventoryAuditLog> logs, CancellationToken ct = default);
}