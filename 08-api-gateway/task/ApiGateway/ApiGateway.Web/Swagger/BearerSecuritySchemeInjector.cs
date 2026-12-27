using System.Text.Json.Nodes;

namespace ApiGateway.Web.Swagger;

/// <summary>
/// Adds an HTTP Bearer security scheme to a downstream OpenAPI document fetched by
/// SwaggerForOcelot, so Swagger UI shows an "Authorize" control where a pre-obtained token
/// can be pasted in and gets attached to every "Try it out" request. How that token is
/// obtained (IdentityServer, Postman, etc.) is outside Swagger UI's concern.
/// </summary>
public static class BearerSecuritySchemeInjector
{
    private const string SchemeName = "Bearer";

    public static string Inject(string swaggerJson)
    {
        var document = JsonNode.Parse(swaggerJson)!.AsObject();

        var components = document["components"]?.AsObject() ?? [];
        document["components"] = components;

        var securitySchemes = components["securitySchemes"]?.AsObject() ?? [];
        components["securitySchemes"] = securitySchemes;

        securitySchemes[SchemeName] = new JsonObject
        {
            ["type"] = "http",
            ["scheme"] = "bearer",
            ["bearerFormat"] = "JWT",
        };

        document["security"] = new JsonArray
        {
            new JsonObject { [SchemeName] = new JsonArray() },
        };

        return document.ToJsonString();
    }
}
