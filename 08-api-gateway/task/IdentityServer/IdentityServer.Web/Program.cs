using IdentityServer.Web;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddRazorPages();

builder.Services
    .AddIdentityServer(options =>
    {
        string? issuerUri = builder.Configuration["IdentityServer:IssuerUri"];
        if (!string.IsNullOrEmpty(issuerUri))
        {
            options.IssuerUri = issuerUri;
        }

        string? cookieSameSiteMode = builder.Configuration["IdentityServer:CookieSameSiteMode"];
        if (!string.IsNullOrEmpty(cookieSameSiteMode) && Enum.TryParse<SameSiteMode>(cookieSameSiteMode, ignoreCase: true, out var sameSiteMode))
        {
            options.Authentication.CookieSameSiteMode = sameSiteMode;
        }
    })
    .AddInMemoryIdentityResources(Config.IdentityResources)
    .AddInMemoryApiScopes(Config.ApiScopes)
    .AddInMemoryApiResources(Config.ApiResources)
    .AddInMemoryClients(Config.Clients)
    .AddTestUsers(TestUsers.Users);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseIdentityServer();
app.MapRazorPages();

app.Run();
