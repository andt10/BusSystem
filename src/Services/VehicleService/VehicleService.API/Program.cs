using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.Observability;
using Bus.BuildingBlocks.EventBus;
using Microsoft.Extensions.FileProviders;
using VehicleService.API.Assignments;
using VehicleService.API.Categories;
using VehicleService.API.Drivers;
using VehicleService.API.Fleet;
using VehicleService.API.Internal;
using VehicleService.API.Maintenance;
using VehicleService.API.Suppliers;
using VehicleService.API.Usage;
using VehicleService.API.Middleware;
using VehicleService.Application;
using VehicleService.Infrastructure;
using VehicleService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddBusObservability("vehicle", hc => hc.AddSqlServerReady(builder.Configuration, "VehicleDb"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddVehicleApplication();
builder.Services.AddVehicleInfrastructure(builder.Configuration);
builder.Services.AddBusMassTransit(builder.Configuration, "vehicle", x =>
    x.AddConsumer<VehicleService.Infrastructure.Consumers.BookingCompletedConsumer>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<InternalKeyMiddleware>();
app.UseBusDefaults();
app.UseBusObservability();

var uploadRoot = builder.Configuration["VehicleImages:Root"] ?? "uploads";
var uploadPath = Path.Combine(app.Environment.ContentRootPath, uploadRoot);
Directory.CreateDirectory(uploadPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadPath),
    RequestPath = "/uploads"
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VehicleDbContext>();
    await VehicleDataSeeder.SeedAsync(db, CancellationToken.None);
}

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "vehicle" }));
app.MapInternalEndpoints();
app.MapSupplierEndpoints();
app.MapCategoryEndpoints();
app.MapFleetEndpoints();
app.MapMaintenanceEndpoints();
app.MapDriverEndpoints();
app.MapAssignmentEndpoints();
app.MapUsageLogEndpoints();

app.Run();
