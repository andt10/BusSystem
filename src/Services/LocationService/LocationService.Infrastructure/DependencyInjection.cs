using LocationService.Domain;
using LocationService.Domain.Locations;
using LocationService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LocationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddLocationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("LocationDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=LocationDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";
        services.AddDbContext<LocationDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<ILocationUnitOfWork>(sp => sp.GetRequiredService<LocationDbContext>());
        return services;
    }
}
