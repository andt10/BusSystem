using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchedulingService.Domain;
using SchedulingService.Infrastructure.Persistence;

namespace SchedulingService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSchedulingData(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("SchedulingDataDb")
                 ?? configuration.GetConnectionString("SchedulingDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=SchedulingDataDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";
        services.AddDbContext<SchedulingDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<ITripScheduleRepository, TripScheduleRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SchedulingDbContext>());
        return services;
    }
}
