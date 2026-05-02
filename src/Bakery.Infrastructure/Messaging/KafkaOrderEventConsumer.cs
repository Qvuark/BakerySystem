using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Bakery.Core.Events;
using Bakery.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Bakery.Infrastructure.Messaging;

public class KafkaOrderEventConsumer : BackgroundService
{

    private readonly ILogger<KafkaOrderEventConsumer> _logger;
    private readonly KafkaSettings _settings;
    private readonly IHubContext<OrderHub> _hub;
    private readonly IConsumer<string, string> _consumer;
    public KafkaOrderEventConsumer(
        ILogger<KafkaOrderEventConsumer> logger,
        IOptions<KafkaSettings> settings,
        IHubContext<OrderHub> hub)
    {
        _logger = logger;
        _settings = settings.Value;
        _hub = hub;

        var config = new ConsumerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            GroupId = _settings.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true,
            MaxPollIntervalMs = 300000,
        };

        _consumer = new ConsumerBuilder<string, string>(config).Build();
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_settings.OrderEventsTopic);

        await Task.Run(() =>
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = _consumer.Consume(stoppingToken);
                    _ = HandleMessageAsync(result.Message.Value, stoppingToken);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error consuming Kafka message");
                }
            }
        }, stoppingToken);

        _consumer.Close();
    }
    private async Task HandleMessageAsync(string raw, CancellationToken ct)
    {
        try
        {
            using var doc = JsonDocument.Parse(raw);
            var eventType = doc.RootElement.GetProperty("type").GetString();
            var payload = doc.RootElement.GetProperty("payload");
            switch (eventType)
            {
                case "OrderCreated":
                    var created = JsonSerializer.Deserialize<OrderCreatedEvent>(payload);
                    await _hub.Clients.All.SendAsync("OrderCreated", created, ct);
                    break;
                case "OrderStatusChanged":
                    var statusChanged = JsonSerializer.Deserialize<OrderStatusChangedEvent>(payload);
                    await _hub.Clients.All.SendAsync("OrderStatusChanged", statusChanged, ct);
                    break;
                default:
                    _logger.LogWarning("Unknown event type: {Type}", eventType);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to handle Kafka message: {Raw}", raw);
        }
    }

    public override void Dispose()
    {
        _consumer.Dispose();
        base.Dispose();
    }
}