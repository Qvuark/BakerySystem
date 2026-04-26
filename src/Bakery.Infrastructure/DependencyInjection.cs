namespace Bakery.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Bakery.Infrastructure.Persistence;
using Bakery.Core.Interfaces;
public static class DependencyInjection
{
   public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
   {

      services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection")).UseSnakeCaseNamingConvention());
      services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
      return services;
   }
}