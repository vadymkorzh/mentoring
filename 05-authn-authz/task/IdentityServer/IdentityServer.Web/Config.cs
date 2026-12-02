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

            // Resource Owner Password Credentials flow: used here so Catalog/Cart service clients
            // can obtain tokens on behalf of a logged-in Manager/Store customer without a browser redirect.
            AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,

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
