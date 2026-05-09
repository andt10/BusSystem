using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RouteService.Domain;
using RouteService.Domain.Routes;
using RouteService.Infrastructure.Persistence;

namespace RouteService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddRouteInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("RouteDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=RouteDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";
        services.AddDbContext<RouteDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<IRouteRepository, RouteRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<RouteDbContext>());
        return services;
    }
}
