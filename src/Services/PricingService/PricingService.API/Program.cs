using Bus.BuildingBlocks.AspNetCore;
using PricingService.API.Internal;
using PricingService.API.Middleware;
using PricingService.API.Pricing;
using PricingService.Application;
using PricingService.Infrastructure;
using PricingService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddPricingApplication();
builder.Services.AddPricingInfrastructure(builder.Configuration);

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
    var db = scope.ServiceProvider.GetRequiredService<PricingDbContext>();
    await PricingDataSeeder.SeedAsync(db, CancellationToken.None);
}

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "pricing" }));
app.MapPricingEndpoints();
app.MapInternalEndpoints();

app.Run();
