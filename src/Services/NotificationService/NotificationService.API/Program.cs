using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.Observability;
using Bus.BuildingBlocks.EventBus;
using Hangfire;
using Hangfire.Dashboard;
using Microsoft.EntityFrameworkCore;
using NotificationService.API;
using NotificationService.API.Notifications;
using NotificationService.Application;
using NotificationService.Application.InApp;
using NotificationService.Infrastructure;
using NotificationService.Infrastructure.Consumers;
using NotificationService.Infrastructure.Jobs;
using NotificationService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddBusObservability("notification", hc =>
    hc.AddSqlServerReady(builder.Configuration, "NotificationDb").AddRabbitMqReady(builder.Configuration));

var notificationCs = builder.Configuration.GetConnectionString("NotificationDb")
                     ?? "Server=(localdb)\\MSSQLLocalDB;Database=NotificationDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(NotificationLogCommandHandlers).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(InAppNotificationHandlers).Assembly);
});
builder.Services.AddNotificationInfrastructure(builder.Configuration);
builder.Services.AddNotificationAuthentication(builder.Configuration);
builder.Services.AddBusMassTransit(builder.Configuration, "notification", cfg =>
{
    cfg.AddConsumer<RouteCreatedConsumer>();
    cfg.AddConsumer<BillingGeneratedConsumer>();
    cfg.AddConsumer<BookingCreatedConsumer>();
    cfg.AddConsumer<BookingConfirmedConsumer>();
    cfg.AddConsumer<BookingCancelledConsumer>();
});

builder.Services.AddHangfire(cfg => cfg
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(notificationCs));

builder.Services.AddHangfireServer();

var app = builder.Build();

await NotificationSqlBootstrap.EnsureDatabaseExistsAsync(notificationCs);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangfireAllowAllAuthorizationFilter() }
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.UseBusDefaults();
app.UseBusObservability();

RecurringJob.AddOrUpdate<IMaintenanceDueAlertJob>(
    "maintenance-due-alerts",
    job => job.RunAsync(CancellationToken.None),
    Cron.Daily(6));

RecurringJob.AddOrUpdate<IPendingBookingAlertJob>(
    "pending-booking-alerts",
    job => job.RunAsync(CancellationToken.None),
    "0 */6 * * *");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "notification" }));
app.MapNotificationEndpoints();
app.MapInAppNotificationEndpoints();

app.Run();

public sealed class HangfireAllowAllAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true;
}
