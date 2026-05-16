using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.Observability;
using LocationService.API.Locations;
using LocationService.Application;
using LocationService.Infrastructure;
using LocationService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddBusObservability("location", hc =>
    hc.AddSqlServerReady(builder.Configuration, "LocationDb").AddRedisReady(builder.Configuration));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLocationApplication();
builder.Services.AddLocationInfrastructure(builder.Configuration);
builder.Services.AddStackExchangeRedisCache(o =>
{
    o.Configuration = builder.Configuration["Redis:Configuration"] ?? "localhost:6379,abortConnect=false";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LocationDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseBusDefaults();
app.UseBusObservability();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "location" }));
app.MapLocationEndpoints();

app.Run();
