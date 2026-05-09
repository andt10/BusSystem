using Bus.BuildingBlocks.AspNetCore;
using VehicleService.API.Internal;
using VehicleService.API.Middleware;
using VehicleService.Application;
using VehicleService.Infrastructure;
using VehicleService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddVehicleApplication();
builder.Services.AddVehicleInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<InternalKeyMiddleware>();
app.UseBusDefaults();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VehicleDbContext>();
    await VehicleDataSeeder.SeedAsync(db, CancellationToken.None);
}

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "vehicle" }));
app.MapInternalEndpoints();

app.Run();
