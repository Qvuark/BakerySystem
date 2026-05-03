using Bakery.Core.DTOs;
using Bakery.Core.Entities;
using Bakery.Core.DTOs.Orders;
namespace Bakery.Core.Interfaces.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct = default);
    Task<Order?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<Order>> GetFilteredAsync(OrderFilter filter, CancellationToken ct = default);
    Task<Order?> GetByIdWithEverythingAsync(Guid id, CancellationToken ct = default);
    Task<List<Order>> GetStaleNewOrdersAsync(DateTimeOffset olderThan,CancellationToken ct = default);
    
}