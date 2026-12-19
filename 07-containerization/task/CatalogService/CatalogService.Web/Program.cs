using Asp.Versioning;
using CatalogService.BLL.Services;
using CatalogService.Infrastructure.EfCore;
using CatalogService.Web.Authorization;
using CatalogService.Web.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
})
.AddOpenApi();

builder.Services.AddMessageBus(builder.Configuration);

builder.Services.AddEfCoreRepositories(builder.Configuration.GetConnectionString("Default")!);
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["IdentityServer:Authority"];
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.MapInboundClaims = false;
        options.TokenValidationParameters.ValidateAudience = true;
        options.TokenValidationParameters.ValidAudience = builder.Configuration["IdentityServer:ApiResourceName"];
        options.TokenValidationParameters.RoleClaimType = "role";
    });

builder.Services
    .AddAuthorizationBuilder()
    .AddPolicy(Policies.ManagerOnly, policy => policy.RequireRole(Roles.Manager));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetService<CatalogDbContext>();
    context?.Database.EnsureCreated();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseMiddleware<AccessTokenLoggingMiddleware>();
app.UseAuthorization();
app.MapControllers();
app.MapOpenApi().WithDocumentPerVersion();

app.Run();

public partial class Program;