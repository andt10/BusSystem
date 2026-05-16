using BookingService.Application.Abstractions;
using BookingService.Application.UsageHistory;
using BookingService.Domain;
using BookingService.Domain.VehicleRequests;
using BookingService.Infrastructure.Export;
using BookingService.Infrastructure.External;
using BookingService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookingService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBookingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("BookingDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=BookingDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserContext, Security.CurrentUserContext>();
        services.AddScoped<IAuditLogger, Audit.EfAuditLogger>();
        services.AddDbContext<BookingDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IVehicleRequestRepository, VehicleRequestRepository>();
        services.AddScoped<IBookingUnitOfWork>(sp => sp.GetRequiredService<BookingDbContext>());
        services.AddScoped<IUsageHistoryExporter, UsageHistoryExporter>();

        services.Configure<VehicleAvailabilityOptions>(configuration.GetSection("VehicleService"));
        services.AddHttpClient<IVehicleAvailabilityClient, VehicleAvailabilityClient>((sp, client) =>
        {
            var opt = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<VehicleAvailabilityOptions>>().Value;
            client.BaseAddress = new Uri(string.IsNullOrWhiteSpace(opt.BaseUrl) ? "http://localhost:5103" : opt.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }
}
