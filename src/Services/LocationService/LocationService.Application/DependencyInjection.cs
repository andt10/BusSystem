using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace LocationService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddLocationApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }
}
