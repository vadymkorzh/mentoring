using System.Net;
using System.Net.Http.Json;
using CatalogService.Web.Dtos;
using Xunit;

namespace CatalogService.Tests.IntegrationTests;

public class ProductEndpointsTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductEndpointsTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "Manager");
    }

    [Fact]
    public async Task AddProduct_ThenList_ReturnsCreatedProduct()
    {
        var request = new ProductRequest { Name = "Laptop", CategoryId = 1, Price = 999.99m, Amount = 10 };

        var postResponse = await _client.PostAsJsonAsync("/api/v1/products", request);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var created = await postResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(created);

        var listResponse = await _client.GetAsync("/api/v1/products");
        listResponse.EnsureSuccessStatusCode();

        var products = await listResponse.Content.ReadFromJsonAsync<PagedResultDto<ProductDto>>();
        Assert.Contains(products!.Items, p => p.Id == created!.Id && p.Name == "Laptop");
    }

    [Fact]
    public async Task GetProperties_ExistingProduct_ReturnsItsFieldsAsProperties()
    {
        var request = new ProductRequest { Name = "Phone", CategoryId = 1, Price = 499.99m, Amount = 5 };
        var postResponse = await _client.PostAsJsonAsync("/api/v1/products", request);
        var created = await postResponse.Content.ReadFromJsonAsync<ProductDto>();

        var response = await _client.GetAsync($"/api/v1/products/{created!.Id}/properties");
        response.EnsureSuccessStatusCode();

        var properties = await response.Content.ReadFromJsonAsync<List<ProductPropertyDto>>();
        Assert.NotNull(properties);
        Assert.Contains(properties, p => p.Name == "Name" && p.Value == "Phone");
        Assert.Contains(properties, p => p.Name == "Price" && p.Value == "499.99");
        Assert.Contains(properties, p => p.Name == "Amount" && p.Value == "5");
    }

    [Fact]
    public async Task GetProperties_ProductNotFound_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/v1/products/999999/properties");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
