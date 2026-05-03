namespace Bakery.Infrastructure;

using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Infrastructure.Persistence;
using Bakery.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Bakery.Infrastructure.Messaging;
using Bakery.Infrastructure.BackgroundJobs;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                .UseSnakeCaseNamingConvention()
        );
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IIngredientRepository, IngredientRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IInventoryAuditLogRepository, InventoryAuditLogRepository>();
        services.AddScoped<IPromoCodeRepository, PromoCodeRepository>();
        services.Configure<KafkaSettings>(configuration.GetSection("Kafka"));
        services.AddScoped<IOrderNotificationService, KafkaOrderNotificationService>();
        services.AddHostedService<KafkaOrderEventConsumer>();
        services.AddHostedService<OrderAutoCancellationService>();

        return services;
    }
}
