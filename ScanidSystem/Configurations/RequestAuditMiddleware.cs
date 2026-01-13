namespace ScanidSystem.Configurations
{
    public class RequestAuditMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestAuditMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Before request
                var ip = context.Connection.RemoteIpAddress?.ToString();
                var path = context.Request.Path;

                await _next(context);

                // After request (optional logging)
            }
            catch (Exception ex)
            {
                // Log error here
                throw;
            }
        }
    }
}
