using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Events;

namespace Bus.BuildingBlocks.Observability;

public static class BusObservabilityExtensions
{
    public static WebApplicationBuilder AddBusObservability(
        this WebApplicationBuilder builder,
        string serviceName,
        Action<IHealthChecksBuilder>? configureHealth = null)
    {
        var options = builder.Configuration.GetSection(ObservabilityOptions.SectionName).Get<ObservabilityOptions>()
                      ?? new ObservabilityOptions { ServiceName = serviceName };
        if (string.IsNullOrWhiteSpace(options.ServiceName))
            options.ServiceName = serviceName;

        builder.Host.UseSerilog((context, services, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Service", options.ServiceName)
                .Enrich.WithEnvironmentName()
                .Enrich.WithThreadId()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .WriteTo.Console();

            var seqUrl = options.SeqServerUrl ?? context.Configuration["Seq:ServerUrl"];
            if (!string.IsNullOrWhiteSpace(seqUrl))
                configuration.WriteTo.Seq(seqUrl);

            var logPath = Path.Combine("logs", $"{options.ServiceName}-.log");
            configuration.WriteTo.File(logPath, rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14);
        });

        var otlp = options.OtlpEndpoint ?? builder.Configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317";
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(options.ServiceName))
            .WithTracing(t =>
            {
                t.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddEntityFrameworkCoreInstrumentation()
                    .AddOtlpExporter(e => e.Endpoint = new Uri(otlp));
            })
            .WithMetrics(m =>
            {
                m.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();
                if (options.EnablePrometheusMetrics)
                    m.AddPrometheusExporter(o => o.ScrapeEndpointPath = "/metrics");
                m.AddOtlpExporter(e => e.Endpoint = new Uri(otlp));
            });

        var health = builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]);

        configureHealth?.Invoke(health);
        return builder;
    }

    public static WebApplication UseBusObservability(this WebApplication app, bool enablePrometheus = false)
    {
        if (enablePrometheus)
            app.MapPrometheusScrapingEndpoint();

        app.UseSerilogRequestLogging();
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = r => r.Tags.Contains("live")
        });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = r => r.Tags.Contains("ready")
        });
        return app;
    }

    public static IHealthChecksBuilder AddSqlServerReady(
        this IHealthChecksBuilder builder,
        IConfiguration configuration,
        string connectionName = "DefaultConnection")
    {
        var cs = configuration.GetConnectionString(connectionName);
        if (!string.IsNullOrWhiteSpace(cs))
            builder.AddSqlServer(cs, name: connectionName, tags: ["ready", "db"]);
        return builder;
    }

    public static IHealthChecksBuilder AddRedisReady(
        this IHealthChecksBuilder builder,
        IConfiguration configuration)
    {
        var redis = configuration["Redis:Configuration"];
        if (!string.IsNullOrWhiteSpace(redis))
            builder.AddRedis(redis, name: "redis", tags: ["ready"]);
        return builder;
    }

    public static IHealthChecksBuilder AddRabbitMqReady(
        this IHealthChecksBuilder builder,
        IConfiguration configuration)
    {
        var rabbit = configuration.GetSection("RabbitMq");
        var host = rabbit["Host"];
        if (string.IsNullOrWhiteSpace(host))
            return builder;

        var user = rabbit["Username"] ?? "guest";
        var pass = rabbit["Password"] ?? "guest";
        var uri = new Uri($"amqp://{user}:{pass}@{host}:5672/");
        builder.AddRabbitMQ(_ => Task.FromResult(uri), name: "rabbitmq", tags: ["ready"]);
        return builder;
    }
}
