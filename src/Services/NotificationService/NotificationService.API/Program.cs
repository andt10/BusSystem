using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.EventBus;
using NotificationService.Infrastructure;
using NotificationService.Infrastructure.Consumers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddNotificationInfrastructure(builder.Configuration);
builder.Services.AddBusMassTransit(builder.Configuration, "notification", cfg =>
{
    cfg.AddConsumer<RouteCreatedConsumer>();
    cfg.AddConsumer<BillingGeneratedConsumer>();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseBusDefaults();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "notification" }));

app.Run();
