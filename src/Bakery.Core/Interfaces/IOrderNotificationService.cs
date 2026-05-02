namespace Bakery.Core.Interfaces;

using Bakery.Core.Entities;
using Bakery.Core.Enums;

public interface IOrderNotificationService
{
    Task NotifyOrderCreatedAsync(Order order, CancellationToken ct = default);
    Task NotifyOrderStatusChangedAsync(Guid orderId, OrderStatus oldStatus, OrderStatus newStatus, CancellationToken ct = default);
}