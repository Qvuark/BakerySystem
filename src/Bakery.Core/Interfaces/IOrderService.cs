using Bakery.Core.DTOs;
using Bakery.Core.DTOs.Orders;

namespace Bakery.Core.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken ct = default);
    Task<PagedResult<OrderResponse>> GetOrdersAsync(OrderFilter filter, CancellationToken ct = default);
    Task<OrderResponse> GetOrderByIdAsync(Guid id, CancellationToken ct = default);
    Task<OrderResponse> ChangeStatusAsync(Guid id, ChangeStatusRequest request, CancellationToken ct = default);
    Task<OrderResponse> CancelOrderAsync(Guid id, CancellationToken ct = default);
    Task AutoCancelAsync(Guid id, CancellationToken ct = default);
}