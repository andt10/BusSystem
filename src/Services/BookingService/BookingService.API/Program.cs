using BookingService.API.Bookings;
using BookingService.API.Extensions;
using BookingService.API.VehicleRequests;
using BookingService.Application;
using BookingService.Infrastructure;
using BookingService.Infrastructure.Persistence;
using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.EventBus;
using Bus.BuildingBlocks.Observability;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddBusObservability("booking", hc => hc.AddSqlServerReady(builder.Configuration, "BookingDb"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBookingApplication();
builder.Services.AddBookingInfrastructure(builder.Configuration);
builder.Services.AddBookingJwtAuthentication(builder.Configuration);
builder.Services.AddBusMassTransit(builder.Configuration, "booking", configureConsumers: null);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
    await db.Database.MigrateAsync();
    await BookingDbSeed.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseBusDefaults();
app.UseBusObservability();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "booking" })).AllowAnonymous();
app.MapBookingEndpoints();
app.MapVehicleRequestEndpoints();

app.Run();

public partial class Program;
