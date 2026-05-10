using Bakery.Core.DTOs;
using Bakery.Core.Entities;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Bakery.Core.DTOs.Inventory;
using Bakery.Core.Enums;

namespace Bakery.Infrastructure.Repositories;

public class InventoryAuditLogRepository : IInventoryAuditLogRepository
{
    private readonly AppDbContext _context;
    public InventoryAuditLogRepository(AppDbContext context) => _context = context;

    public async Task AddRangeAsync(IEnumerable<InventoryAuditLog> logs, CancellationToken ct = default)
        => await _context.InventoryAuditLogs.AddRangeAsync(logs, ct);

    public async Task<PagedResult<InventoryAuditLog>> GetFilteredAsync(AuditLogFilter filter, CancellationToken ct = default)
    {
        var query = _context.InventoryAuditLogs.AsQueryable();
        if (filter.IngredientId is not null)
            query = query.Where(l => l.IngredientId == filter.IngredientId);
        if (filter.OrderId is not null)
            query = query.Where(l => l.OrderId == filter.OrderId);
        if (!string.IsNullOrWhiteSpace(filter.Operation))
        {
            if (Enum.TryParse<AuditOperation>(filter.Operation, true, out var op))
                query = query.Where(l => l.Operation == op);
            else
                return new PagedResult<InventoryAuditLog>(0, filter.Page, filter.PageSize, []);
        }
        if (filter.From is not null)
            query = query.Where(l => l.CreatedAt >= filter.From.Value);
        if (filter.To is not null)
            query = query.Where(l => l.CreatedAt <= filter.To.Value);
        var total = await query.CountAsync(ct);
        var items = await query
            .Include(l => l.Ingredient)
            .OrderByDescending(l => l.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);
        return new PagedResult<InventoryAuditLog>(total,filter.Page, filter.PageSize, items);
    }
}