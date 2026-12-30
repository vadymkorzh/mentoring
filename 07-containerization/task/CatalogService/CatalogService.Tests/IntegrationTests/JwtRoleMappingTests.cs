using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CatalogService.Infrastructure.EfCore;
using CatalogService.Web.Dtos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Xunit;

namespace CatalogService.Tests.IntegrationTests;

public class JwtRoleMappingTests(JwtRoleMappingTests.Factory factory) : IClassFixture<JwtRoleMappingTests.Factory>
{
    private static readonly SymmetricSecurityKey SigningKey =
        new(Encoding.UTF8.GetBytes("test-signing-key-at-least-32-bytes-long!"));

    [Theory]
    [InlineData("Manager", HttpStatusCode.Created)]
    [InlineData("Store customer", HttpStatusCode.Forbidden)]
    public async Task AddProduct_WithRealJwt_RoleClaimIsHonoredByManagerOnlyPolicy(string role, HttpStatusCode expected)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(role));
        var request = new ProductRequest { Name = "Monitor", CategoryId = 1, Price = 199.99m, Amount = 1 };

        var response = await client.PostAsJsonAsync("/api/v1/products", request);

        Assert.Equal(expected, response.StatusCode);
    }

    private static string CreateToken(string role)
    {
        var claims = new[] { new Claim("role", role) };
        var creds = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(claims: claims, signingCredentials: creds, expires: DateTime.UtcNow.AddMinutes(5));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public class Factory : WebApplicationFactory<Program>
    {
        private readonly string _connectionString =
            $"Server=(localdb)\\MSSQLLocalDB;Database=CatalogServiceTests_{Guid.NewGuid():N};Trusted_Connection=True;TrustServerCertificate=True;";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.Authority = null;
                    options.TokenValidationParameters.ValidateIssuer = false;
                    options.TokenValidationParameters.ValidateAudience = false;
                    options.TokenValidationParameters.IssuerSigningKey = SigningKey;
                });

                services.RemoveAll<DbContextOptions<CatalogDbContext>>();
                services.AddDbContext<CatalogDbContext>(options => options.UseSqlServer(_connectionString));
            });
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            var host = base.CreateHost(builder);

            using var scope = host.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
            context.Database.EnsureCreated();
            TestDatabaseSeeder.SeedBaseCategory(context);

            return host;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                using var context = new CatalogDbContext(
                    new DbContextOptionsBuilder<CatalogDbContext>().UseSqlServer(_connectionString).Options);
                context.Database.EnsureDeleted();
            }
        }
    }
}
