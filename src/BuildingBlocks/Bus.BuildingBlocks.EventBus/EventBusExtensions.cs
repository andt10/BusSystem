using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bus.BuildingBlocks.EventBus;

public static class EventBusExtensions
{
    /// <summary>
    /// Registers RabbitMQ-backed MassTransit. Call <paramref name="configureConsumers"/> from host APIs that consume messages.
    /// </summary>
    public static IServiceCollection AddBusMassTransit(
        this IServiceCollection services,
        IConfiguration configuration,
        string endpointPrefix,
        Action<IBusRegistrationConfigurator>? configureConsumers = null)
    {
        var rabbit = configuration.GetSection("RabbitMq");
        var host = rabbit["Host"] ?? "localhost";
        var user = rabbit["Username"] ?? "guest";
        var pass = rabbit["Password"] ?? "guest";
        var vhost = rabbit["VirtualHost"] ?? "/";

        services.AddMassTransit(x =>
        {
            configureConsumers?.Invoke(x);

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(host, vhost, h =>
                {
                    h.Username(user);
                    h.Password(pass);
                });

                if (configureConsumers is not null)
                    cfg.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter(endpointPrefix, false));
            });
        });

        return services;
    }
}
