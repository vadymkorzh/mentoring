using Duende.IdentityServer;
using Duende.IdentityServer.Events;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using Duende.IdentityServer.Test;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityServer.Web.Pages.Login;

[AllowAnonymous]
public class Index : PageModel
{
    private readonly TestUserStore _users;
    private readonly IIdentityServerInteractionService _interaction;
    private readonly IEventService _events;

    [BindProperty]
    public InputModel Input { get; set; } = default!;

    public Index(
        IIdentityServerInteractionService interaction,
        IEventService events,
        TestUserStore? users = null)
    {
        _users = users ?? throw new InvalidOperationException(
            "Please call 'AddTestUsers(TestUsers.Users)' on the IIdentityServerBuilder.");
        _interaction = interaction;
        _events = events;
    }

    public IActionResult OnGet(string? returnUrl)
    {
        Input = new InputModel { ReturnUrl = returnUrl };
        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        var context = await _interaction.GetAuthorizationContextAsync(Input.ReturnUrl, HttpContext.RequestAborted);

        if (Input.Button != "login")
        {
            if (context != null)
            {
                ArgumentNullException.ThrowIfNull(Input.ReturnUrl);
                await _interaction.DenyAuthorizationAsync(context, InteractionError.AccessDenied, HttpContext.RequestAborted);
                return Redirect(Input.ReturnUrl);
            }
            return Redirect("~/");
        }

        if (ModelState.IsValid)
        {
            if (_users.ValidateCredentials(Input.Username!, Input.Password!))
            {
                var user = _users.FindByUsername(Input.Username!);

                await _events.RaiseAsync(
                    new UserLoginSuccessEvent(user.Username, user.SubjectId, user.Username, clientId: context?.Client.ClientId),
                    HttpContext.RequestAborted);

                var props = new AuthenticationProperties();
                if (Input.RememberLogin)
                {
                    props.IsPersistent = true;
                    props.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30);
                }

                var isUser = new IdentityServerUser(user.SubjectId) { DisplayName = user.Username };
                await HttpContext.SignInAsync(isUser, props);

                if (context != null)
                {
                    ArgumentNullException.ThrowIfNull(Input.ReturnUrl);
                    return Redirect(Input.ReturnUrl);
                }

                if (Url.IsLocalUrl(Input.ReturnUrl))
                    return Redirect(Input.ReturnUrl!);

                return Redirect("~/");
            }

            await _events.RaiseAsync(
                new UserLoginFailureEvent(Input.Username, "invalid credentials", clientId: context?.Client.ClientId),
                HttpContext.RequestAborted);

            ModelState.AddModelError(string.Empty, "Invalid username or password");
        }

        return Page();
    }

    public class InputModel
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public bool RememberLogin { get; set; }
        public string? ReturnUrl { get; set; }
        public string? Button { get; set; }
    }
}
