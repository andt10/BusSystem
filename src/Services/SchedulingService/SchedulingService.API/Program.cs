using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.EventBus;
using Hangfire;
using Hangfire.Dashboard;
using SchedulingService.API;
using SchedulingService.Application;
using SchedulingService.Application.Abstractions;

var builder = WebApplication.CreateBuilder(args);

var hangfireCs = builder.Configuration.GetConnectionString("SchedulingDb")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=SchedulingDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;";

builder.Services.AddHangfire(cfg => cfg
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(hangfireCs));

builder.Services.AddHangfireServer();
builder.Services.AddScoped<ITripSchedulePublisher, TripSchedulePublisher>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBusMassTransit(builder.Configuration, "scheduling", configureConsumers: null);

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

RecurringJob.AddOrUpdate<ITripSchedulePublisher>(
    "stub-trip-schedule",
    x => x.PublishStubTripAsync(),
    "*/15 * * * *");

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "scheduling" }));

app.Run();

public sealed class HangfireAllowAllAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true;
}
