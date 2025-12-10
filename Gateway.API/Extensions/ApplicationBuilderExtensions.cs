using Gateway.API.Middleware;

namespace Gateway.API.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseGatewayPipeline(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        return app;
    }
}
