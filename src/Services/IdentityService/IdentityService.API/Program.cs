using Bus.BuildingBlocks.AspNetCore;
using Bus.BuildingBlocks.Observability;
using Bus.BuildingBlocks.EventBus;
using IdentityService.API.Identity;
using IdentityService.Application;
using IdentityService.Domain.Users;
using IdentityService.Infrastructure;
using IdentityService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddBusObservability("identity", hc => hc.AddSqlServerReady(builder.Configuration, "IdentityDb"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: `Bearer {token}`",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
});
builder.Services.AddIdentityApplication();
builder.Services.AddIdentityInfrastructure(builder.Configuration);
builder.Services.AddBusMassTransit(builder.Configuration, "identity", configureConsumers: null);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    await IdentityDbInitializer.EnsureSchemaAsync(db);

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
    foreach (var roleName in RoleNames.All)
    {
        if (await roleManager.RoleExistsAsync(roleName))
            continue;
        var created = await roleManager.CreateAsync(new ApplicationRole(roleName));
        if (!created.Succeeded)
            throw new InvalidOperationException($"Could not create role {roleName}: {string.Join("; ", created.Errors.Select(e => e.Description))}");
    }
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

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "identity" }));
app.MapIdentityEndpoints();
app.MapUsersEndpoints();

app.Run();

public partial class Program;
