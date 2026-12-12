using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityServer.Web.Pages.Logout;

[AllowAnonymous]
public class LoggedOut : PageModel
{
    private readonly IIdentityServerInteractionService _interaction;

    public LoggedOutViewModel View { get; set; } = default!;

    public LoggedOut(IIdentityServerInteractionService interaction)
    {
        _interaction = interaction;
    }

    public async Task OnGet(string? logoutId)
    {
        var logout = await _interaction.GetLogoutContextAsync(logoutId, HttpContext.RequestAborted);

        View = new LoggedOutViewModel
        {
            PostLogoutRedirectUri = logout?.PostLogoutRedirectUri,
            ClientName = string.IsNullOrEmpty(logout?.ClientName) ? logout?.ClientId : logout.ClientName,
            SignOutIframeUrl = logout?.SignOutIFrameUrl,
        };
    }

    public class LoggedOutViewModel
    {
        public string? PostLogoutRedirectUri { get; set; }
        public string? ClientName { get; set; }
        public string? SignOutIframeUrl { get; set; }
    }
}
