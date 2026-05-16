using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VehicleService.Domain;
using VehicleService.Domain.Fleet;
using VehicleService.Domain.Suppliers;
using VehicleService.Infrastructure.Persistence;
using VehicleService.Infrastructure.Persistence.Fleet;
using VehicleService.Infrastructure.Storage;

namespace VehicleService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddVehicleInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("VehicleDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=VehicleDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";
        services.AddDbContext<VehicleDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<ISupplierReadRepository>(sp => sp.GetRequiredService<ISupplierRepository>());
        services.AddScoped<IVehicleCategoryRepository, VehicleCategoryRepository>();
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IVehicleFeatureRepository, VehicleFeatureRepository>();
        services.AddScoped<IVehicleImageStorage, LocalVehicleImageStorage>();
        services.AddScoped<IMaintenanceRecordRepository, MaintenanceRecordRepository>();
        services.AddScoped<IDriverRepository, DriverRepository>();
        services.AddScoped<IVehicleUsageLogRepository, VehicleUsageLogRepository>();
        services.AddScoped<ITripAssignmentRepository, TripAssignmentRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<VehicleDbContext>());
        return services;
    }
}
