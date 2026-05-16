using Bus.BuildingBlocks.AspNetCore;
using ReportService.API.Reports;
using ReportService.Application;
using ReportService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddReportApplication();
builder.Services.AddReportInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseBusDefaults();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "reports" }));
app.MapReportEndpoints();

app.Run();
