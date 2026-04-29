using Bakery.Core.Entities;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Infrastructure.Repositories;

public class InventoryAuditLogRepository : IInventoryAuditLogRepository
{
    private readonly AppDbContext _context;
    public InventoryAuditLogRepository(AppDbContext context) => _context = context;

    public async Task AddRangeAsync(IEnumerable<InventoryAuditLog> logs, CancellationToken ct = default)
        => await _context.InventoryAuditLogs.AddRangeAsync(logs, ct);
}