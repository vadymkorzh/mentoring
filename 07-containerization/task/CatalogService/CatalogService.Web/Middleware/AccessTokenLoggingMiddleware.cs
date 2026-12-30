using System.IdentityModel.Tokens.Jwt;

namespace CatalogService.Web.Middleware;

/// <summary>
/// Logs identity access token details (subject, role, permissions, expiry) for every incoming request that carries one.
/// </summary>
public class AccessTokenLoggingMiddleware(RequestDelegate next, ILogger<AccessTokenLoggingMiddleware> logger)
{
    private static readonly JwtSecurityTokenHandler TokenHandler = new();

    public async Task InvokeAsync(HttpContext context)
    {
        string? header = context.Request.Headers.Authorization;

        if (header is not null
            && header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            && TokenHandler.CanReadToken(header["Bearer ".Length..]))
        {
            var token = TokenHandler.ReadJwtToken(header["Bearer ".Length..]);

            string? subject = token.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            string? role = token.Claims.FirstOrDefault(c => c.Type == "role")?.Value;
            string[] permissions = token.Claims.Where(c => c.Type == "permission").Select(c => c.Value).ToArray();
            string? clientId = token.Claims.FirstOrDefault(c => c.Type == "client_id")?.Value;

            logger.LogInformation(
                "Access token presented: Subject={Subject}, Role={Role}, Permissions={Permissions}, ClientId={ClientId}, Expires={Expires:u}",
                subject, role, string.Join(',', permissions), clientId, token.ValidTo);
        }

        await next(context);
    }
}
