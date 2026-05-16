using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.Observability;
using Bus.BuildingBlocks.EventBus;
using Microsoft.EntityFrameworkCore;
using RouteService.API.Routes;
using RouteService.Application;
using RouteService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddBusObservability("route", hc =>
    hc.AddSqlServerReady(builder.Configuration, "RouteDb")
        .AddRedisReady(builder.Configuration)
        .AddRabbitMqReady(builder.Configuration));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRouteApplication();
builder.Services.AddRouteInfrastructure(builder.Configuration);
builder.Services.AddBusMassTransit(builder.Configuration, "route", configureConsumers: null);
builder.Services.AddStackExchangeRedisCache(o =>
{
    o.Configuration = builder.Configuration["Redis:Configuration"] ?? "localhost:6379,abortConnect=false";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RouteService.Infrastructure.Persistence.RouteDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseBusDefaults();
app.UseBusObservability();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "route" }));

app.MapRouteEndpoints();

app.Run();
