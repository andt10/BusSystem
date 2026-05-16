using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using ReportService.Application.Abstractions;
using ReportService.Application.Export;

namespace ReportService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddReportApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddSingleton<IReportFileExporter, ReportFileExporter>();
        return services;
    }
}
