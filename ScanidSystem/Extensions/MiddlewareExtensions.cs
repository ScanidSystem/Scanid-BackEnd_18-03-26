using ScanidSystem.Configurations;

namespace ScanidSystem.Extensions
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseApplicationMiddleware(
            this IApplicationBuilder app)
        {
            app.UseMiddleware<RequestAuditMiddleware>();
            return app;
        }
    }
}
