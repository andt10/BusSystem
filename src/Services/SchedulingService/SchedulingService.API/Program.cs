using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.Observability;
using Bus.BuildingBlocks.EventBus;
using Hangfire;
using Hangfire.Dashboard;
using Microsoft.EntityFrameworkCore;
using SchedulingService.API;
using SchedulingService.API.Scheduling;
using SchedulingService.Application;
using SchedulingService.Application.Abstractions;
using SchedulingService.Infrastructure;
using SchedulingService.Infrastructure.Consumers;
using SchedulingService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddBusObservability("scheduling", hc =>
    hc.AddSqlServerReady(builder.Configuration, "SchedulingDb").AddRabbitMqReady(builder.Configuration));

var hangfireCs = builder.Configuration.GetConnectionString("SchedulingDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=SchedulingDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";

builder.Services.AddHangfire(cfg => cfg
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(hangfireCs));

builder.Services.AddHangfireServer();
builder.Services.AddScoped<ITripSchedulePublisher, TripSchedulePublisher>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TripScheduleCommandHandlers).Assembly));
builder.Services.AddSchedulingData(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBusMassTransit(builder.Configuration, "scheduling", cfg =>
{
    cfg.AddConsumer<VehicleStatusChangedConsumer>();
});

var app = builder.Build();

await SchedulingSqlBootstrap.EnsureDatabaseExistsAsync(hangfireCs);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangfireAllowAllAuthorizationFilter() }
    });
}

app.UseBusDefaults();
app.UseBusObservability();

RecurringJob.AddOrUpdate<ITripSchedulePublisher>(
    "stub-trip-schedule",
    x => x.PublishStubTripAsync(),
    "*/15 * * * *");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SchedulingDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "scheduling" }));
app.MapTripScheduleEndpoints();

app.Run();

public sealed class HangfireAllowAllAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true;
}
