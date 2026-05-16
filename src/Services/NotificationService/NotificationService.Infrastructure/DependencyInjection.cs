using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Application.Abstractions;
using NotificationService.Domain;
using NotificationService.Infrastructure.Alerts;
using NotificationService.Infrastructure.Auth;
using NotificationService.Infrastructure.Email;
using NotificationService.Infrastructure.InApp;
using NotificationService.Infrastructure.Jobs;
using NotificationService.Infrastructure.Options;
using NotificationService.Infrastructure.Persistence;

namespace NotificationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SmtpOptions>(configuration.GetSection("Smtp"));
        services.Configure<AlertOptions>(configuration.GetSection(AlertOptions.SectionName));
        services.AddSingleton<IEmailSender, MailKitEmailSender>();

        var cs = configuration.GetConnectionString("NotificationDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=NotificationDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";
        services.AddDbContext<NotificationDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();
        services.AddScoped<IInAppNotificationRepository, InAppNotificationRepository>();
        services.AddScoped<IInAppNotificationWriter, InAppNotificationWriter>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<NotificationDbContext>());

        services.AddScoped<IAdminUserResolver, ConfigAdminUserResolver>();
        services.AddScoped<IMaintenanceAlertSource, MaintenanceAlertSource>();
        services.AddScoped<IBookingAlertSource, BookingAlertSource>();
        services.AddScoped<IMaintenanceDueAlertJob, MaintenanceDueAlertJob>();
        services.AddScoped<IPendingBookingAlertJob, PendingBookingAlertJob>();

        var internalKey = configuration["ServiceAuth:InternalKey"] ?? "";
        services.AddHttpClient("VehicleAlerts", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            if (!string.IsNullOrEmpty(internalKey))
                client.DefaultRequestHeaders.Add("X-Internal-Key", internalKey);
        });
        services.AddHttpClient("BookingAlerts", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            if (!string.IsNullOrEmpty(internalKey))
                client.DefaultRequestHeaders.Add("X-Internal-Key", internalKey);
        });

        return services;
    }

    public static IServiceCollection AddNotificationAuthentication(this IServiceCollection services, IConfiguration configuration) =>
        JwtAuthenticationExtensions.AddNotificationAuthentication(services, configuration);
}
