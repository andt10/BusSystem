using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Bus.BuildingBlocks.AspNetCore.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, IHostEnvironment env, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            var body = new
            {
                title = "Server error",
                detail = env.IsDevelopment() ? ex.Message : "An unexpected error occurred.",
                correlationId = context.Items["CorrelationId"]?.ToString()
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(body));
        }
    }
}
