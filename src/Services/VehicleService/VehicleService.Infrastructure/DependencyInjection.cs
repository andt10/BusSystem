using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VehicleService.Domain.Suppliers;
using VehicleService.Infrastructure.Persistence;

namespace VehicleService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddVehicleInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("VehicleDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=VehicleDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";
        services.AddDbContext<VehicleDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<ISupplierReadRepository, SupplierReadRepository>();
        return services;
    }
}
