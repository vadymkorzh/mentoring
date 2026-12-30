using System.Net;
using System.Net.Http.Json;
using CatalogService.Web.Dtos;
using Xunit;

namespace CatalogService.Tests.IntegrationTests;

public class AuthorizationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public AuthorizationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetProducts_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetProducts_AsStoreCustomer_ReturnsOk()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "Store customer");

        var response = await client.GetAsync("/api/v1/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AddProduct_AsStoreCustomer_ReturnsForbidden()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "Store customer");
        var request = new ProductRequest { Name = "Phone", CategoryId = 1, Price = 599.99m, Amount = 5 };

        var response = await client.PostAsJsonAsync("/api/v1/products", request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AddProduct_AsManager_ReturnsCreated()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "Manager");
        var request = new ProductRequest { Name = "Tablet", CategoryId = 1, Price = 399.99m, Amount = 3 };

        var response = await client.PostAsJsonAsync("/api/v1/products", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
