using Bakery.Core.Entities;
using Bakery.Core.Events;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Bakery.Core.Interfaces;
using Bakery.Core.Enums;


namespace Bakery.Infrastructure.Messaging;

public class KafkaOrderNotificationService : IOrderNotificationService, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaSettings _settings;
    public KafkaOrderNotificationService(IOptions<KafkaSettings> settings)
    {
        _settings = settings.Value;
        var config = new ProducerConfig { BootstrapServers = _settings.BootstrapServers };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }
    public async Task NotifyOrderCreatedAsync(Order order, CancellationToken ct = default)
    {
        var evt = new OrderCreatedEvent
        {
            OrderId = order.Id,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            FinalPrice = order.FinalPrice,
            EstimatedReadyAt = order.EstimatedReadyAt,
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(i => new OrderItemEventDto
            {
                ProductName = i.Product.Name,
                Quantity = i.Quantity,
                PriceAtOrder = i.PriceAtOrder
            }).ToList()
        };
        await PublishAsync("OrderCreated", order.Id.ToString(), evt, ct);
    }
    public async Task NotifyOrderStatusChangedAsync(Guid orderId, OrderStatus oldStatus, OrderStatus newStatus, CancellationToken ct = default)
    {
        var evt = new OrderStatusChangedEvent
        {
            OrderId = orderId,
            OldStatus = oldStatus.ToString(),
            NewStatus = newStatus.ToString(),
            UpdatedAt = DateTimeOffset.UtcNow
        };
        await PublishAsync("OrderStatusChanged", orderId.ToString(), evt, ct);
    }
    private async Task PublishAsync<T>(string eventType, string key, T payload, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(new { type = eventType, payload });
        await _producer.ProduceAsync(_settings.OrderEventsTopic, 
                                    new Message<string, string> { Key = key, Value = json }, ct);
    }
    public void Dispose()
    {
        _producer.Dispose();
    }
}