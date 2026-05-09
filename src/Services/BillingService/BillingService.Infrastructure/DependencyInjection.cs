using BillingService.Application.Abstractions;
using BillingService.Domain;
using BillingService.Domain.Billing;
using BillingService.Infrastructure.External;
using BillingService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BillingService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBillingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("BillingDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=BillingDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";
        services.AddDbContext<BillingDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<IBillingPeriodRepository, BillingPeriodRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BillingDbContext>());
        services.AddSingleton<IFuelPriceProvider, StubFuelPriceProvider>();

        services.Configure<VehiclePricingOptions>(configuration.GetSection("VehicleService"));
        services.AddHttpClient<IVehiclePricingClient, VehiclePricingClient>((sp, client) =>
        {
            var opt = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<VehiclePricingOptions>>().Value;
            client.BaseAddress = new Uri(string.IsNullOrWhiteSpace(opt.BaseUrl) ? "http://localhost:5103" : opt.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }
}
