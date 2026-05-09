using Bus.BuildingBlocks.AspNetCore.Middleware;
using Microsoft.AspNetCore.Builder;

namespace Bus.BuildingBlocks.AspNetCore;

public static class WebApplicationBuilderExtensions
{
    public static WebApplication UseBusDefaults(this WebApplication app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        return app;
    }
}
