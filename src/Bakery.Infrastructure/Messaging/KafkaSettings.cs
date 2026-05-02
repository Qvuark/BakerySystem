namespace Bakery.Infrastructure.Messaging;

public class KafkaSettings
{
    public string BootstrapServers { get; set; } = default!;
    public string GroupId { get; set; } = default!;
    public string OrderEventsTopic { get; set; } = default!;
}