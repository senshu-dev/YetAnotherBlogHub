using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace BlogHub.Identity.Configuration;

public static class IdentityServerConfiguration
{
    public const string ApiScopeName = "BlogHubAPI";
    public const string SpaClientId = "bloghub-spa";

    public static IEnumerable<IdentityResource> IdentityResources =>
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile()
    ];

    public static IEnumerable<ApiScope> ApiScopes =>
    [
        new(ApiScopeName, "BlogHub API")
    ];

    public static IEnumerable<ApiResource> ApiResources =>
    [
        new(ApiScopeName, "BlogHub API")
        {
            Scopes = { ApiScopeName }
        }
    ];

    public static IEnumerable<Client> Clients(IConfiguration configuration)
    {
        var origins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? ["http://localhost:4200"];

        return
        [
            new Client
            {
                ClientId = SpaClientId,
                ClientName = "BlogHub SPA",
                AllowedGrantTypes = GrantTypes.Code,
                RequireClientSecret = false,
                RequirePkce = true,
                AllowAccessTokensViaBrowser = true,
                AllowOfflineAccess = true,
                RequireConsent = false,
                AccessTokenLifetime = 3600,
                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.OfflineAccess,
                    ApiScopeName
                },
                RedirectUris = origins
                    .Select(origin => $"{origin.TrimEnd('/')}/signin-callback")
                    .ToArray(),
                PostLogoutRedirectUris = origins
                    .Select(origin => $"{origin.TrimEnd('/')}/signout-callback")
                    .ToArray(),
                AllowedCorsOrigins = origins
            }
        ];
    }
}
