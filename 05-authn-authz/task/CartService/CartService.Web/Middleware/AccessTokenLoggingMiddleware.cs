namespace CartService.Web.Middleware;

public class AccessTokenLoggingMiddleware(RequestDelegate next, ILogger<AccessTokenLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            string? subject = context.User.FindFirst("sub")?.Value;
            string? role = context.User.FindFirst("role")?.Value;
            string[] permissions = context.User.FindAll("permission").Select(c => c.Value).ToArray();
            string? clientId = context.User.FindFirst("client_id")?.Value;

            logger.LogInformation(
                "Access token presented: Subject={Subject}, Role={Role}, Permissions={Permissions}, ClientId={ClientId}",
                subject, role, string.Join(',', permissions), clientId);
        }

        await next(context);
    }
}
