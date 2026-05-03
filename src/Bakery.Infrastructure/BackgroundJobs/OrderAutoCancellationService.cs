using Microsoft.Extensions.Hosting;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;          
using Microsoft.Extensions.Logging;

namespace Bakery.Infrastructure.BackgroundJobs;

public class OrderAutoCancellationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrderAutoCancellationService> _logger;
    public OrderAutoCancellationService(IServiceScopeFactory scopeFactory, 
        ILogger<OrderAutoCancellationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(TimeSpan.FromMinutes(1),stoppingToken);
                await TickAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Auto-cancellation tick failed");
            }
        }
    }
    private async Task TickAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var orderRepo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
        var stale = await orderRepo.GetStaleNewOrdersAsync(DateTimeOffset.UtcNow.AddMinutes(-15), ct);
        foreach (var order in stale)
            await orderService.AutoCancelAsync(order.Id, ct);
        if (stale.Count > 0)
            _logger.LogInformation("Auto-cancelled {Count} stale orders", stale.Count);
    }
}