using Bakery.Core.Entities;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Bakery.Core.DTOs;
using Bakery.Core.DTOs.Orders;
using Bakery.Core.Enums;

namespace Bakery.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    public OrderRepository(AppDbContext context) => _context = context;
    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        await _context.Orders.AddAsync(order, ct);
    }

    public async Task<Order?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Orders
            .Include(o=>o.Items)
                .ThenInclude(i=>i.Product)
            .FirstOrDefaultAsync(o=>o.Id==id,ct);
    }
    public async Task<Order?> GetByIdWithEverythingAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Orders
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p.ProductIngredients)
                        .ThenInclude(pi => pi.Ingredient)
            .Include(o => o.PromoCode)
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }
    public async Task<PagedResult<Order>> GetFilteredAsync(OrderFilter filter, CancellationToken ct = default)
    {
        var query = _context.Orders.AsQueryable();
        if (!string.IsNullOrEmpty(filter.Status))
        {
            if (Enum.TryParse<OrderStatus>(filter.Status, out var status))
                query = query.Where(o => o.Status == status);
        }
        if (!string.IsNullOrEmpty(filter.Phone))
            query = query.Where(o => o.CustomerPhone == filter.Phone);

        if (filter.From.HasValue)
            query = query.Where(o => o.CreatedAt >= filter.From.Value);

        if (filter.To.HasValue)
            query = query.Where(o => o.CreatedAt <= filter.To.Value);

        var total = await query.CountAsync(ct);

        var items = await query
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Order>(total, filter.Page, filter.PageSize, items);
    }
    public async Task<List<Order>> GetStaleNewOrdersAsync(DateTimeOffset olderThan, CancellationToken ct = default)
    {
        return await _context.Orders
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p.ProductIngredients)
                        .ThenInclude(pi => pi.Ingredient)
            .Include(o => o.PromoCode)
            .Where(o => o.Status == OrderStatus.New && o.CreatedAt < olderThan)
            .ToListAsync(ct);
    }
}