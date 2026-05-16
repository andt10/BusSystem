using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReportService.Application.Abstractions;
using ReportService.Infrastructure.External;

namespace ReportService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddReportInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ReportServiceOptions>(configuration.GetSection("ReportService"));

        services.AddHttpClient("ReportBilling", (sp, client) =>
        {
            var opt = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ReportServiceOptions>>().Value;
            client.BaseAddress = new Uri(opt.BillingBaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(60);
        });

        services.AddHttpClient("ReportScheduling", (sp, client) =>
        {
            var opt = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ReportServiceOptions>>().Value;
            client.BaseAddress = new Uri(opt.SchedulingBaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddHttpClient("ReportRoute", (sp, client) =>
        {
            var opt = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ReportServiceOptions>>().Value;
            client.BaseAddress = new Uri(opt.RouteBaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddHttpClient("ReportVehicle", (sp, client) =>
        {
            var opt = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ReportServiceOptions>>().Value;
            client.BaseAddress = new Uri(opt.VehicleBaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddScoped<IReportDataProvider, ReportDataAggregator>();
        return services;
    }
}
