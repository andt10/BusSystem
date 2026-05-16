using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PricingService.Domain;
using PricingService.Domain.FuelPrices;
using PricingService.Domain.PricingRules;
using PricingService.Infrastructure.Persistence;

namespace PricingService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPricingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("PricingDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=PricingDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";
        services.AddDbContext<PricingDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<IFuelPriceRepository, FuelPriceRepository>();
        services.AddScoped<IPricingRuleRepository, PricingRuleRepository>();
        services.AddScoped<IPricingUnitOfWork>(sp => sp.GetRequiredService<PricingDbContext>());
        return services;
    }
}
