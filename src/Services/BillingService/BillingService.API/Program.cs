using BillingService.API.Billing;
using BillingService.Application;
using BillingService.Infrastructure;
using BillingService.Infrastructure.Persistence;
using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.EventBus;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBillingApplication();
builder.Services.AddBillingInfrastructure(builder.Configuration);
builder.Services.AddBusMassTransit(builder.Configuration, "billing", configureConsumers: null);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseBusDefaults();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "billing" }));
app.MapBillingEndpoints();

app.Run();
