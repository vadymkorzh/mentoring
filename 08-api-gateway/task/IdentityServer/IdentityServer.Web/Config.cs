using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace IdentityServer.Web;

public static class Config
{
    public const string OnlineShopApiScope = "onlineshop.api";

    public static IEnumerable<IdentityResource> IdentityResources =>
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile(),
        new IdentityResource(
            name: "roles",
            displayName: "User roles and permissions",
            userClaims: ["role", "permission"]),
    ];

    public static IEnumerable<ApiScope> ApiScopes =>
    [
        new ApiScope(OnlineShopApiScope, "Online Shop API (Catalog and Cart services)"),
    ];

    public static IEnumerable<ApiResource> ApiResources =>
    [
        new ApiResource("onlineshop", "Online Shop API")
        {
            ApiSecrets = { new Secret("onlineshop.introspection.secret".Sha256()) },
            Scopes = { OnlineShopApiScope },
            UserClaims = ["role", "permission"],
        },
    ];

    public static IEnumerable<Client> Clients =>
    [
        new Client
        {
            ClientId = "onlineshop.client",
            ClientSecrets = { new Secret("onlineshop.client.secret".Sha256()) },

            AllowedGrantTypes = GrantTypes.Code,
            RequirePkce = true,
            RequireConsent = false,

            RedirectUris =
            {
                "https://localhost:7169/scalar/oauth2-redirect",
                "https://localhost:7216/scalar/oauth2-redirect",
                "http://localhost:5287/scalar/oauth2-redirect",
            },
            PostLogoutRedirectUris =
            {
                "https://localhost:7169/",
                "https://localhost:7216/",
            },

            AllowedScopes =
            {
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile,
                "roles",
                OnlineShopApiScope,
            },

            AllowOfflineAccess = true,
            RefreshTokenUsage = TokenUsage.OneTimeOnly,
            RefreshTokenExpiration = TokenExpiration.Sliding,
            SlidingRefreshTokenLifetime = 60 * 60 * 24, // 1 day
            AbsoluteRefreshTokenLifetime = 60 * 60 * 24 * 7, // 7 days

            AccessTokenLifetime = 60 * 15, // 15 minutes
            AccessTokenType = AccessTokenType.Jwt,
        },
    ];
}
