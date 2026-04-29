using Bakery.Core.DTOs.Orders;

namespace Bakery.Core.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken ct = default);
}