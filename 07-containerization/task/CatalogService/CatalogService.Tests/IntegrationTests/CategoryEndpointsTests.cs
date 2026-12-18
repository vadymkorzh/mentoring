using System.Net;
using System.Net.Http.Json;
using CatalogService.Web.Dtos;
using Xunit;

namespace CatalogService.Tests.IntegrationTests;

public class CategoryEndpointsTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CategoryEndpointsTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, "Manager");
    }

    [Fact]
    public async Task AddCategory_ThenList_ReturnsCreatedCategory()
    {
        var request = new CategoryRequest { Name = "Electronics" };

        var postResponse = await _client.PostAsJsonAsync("/api/v1/categories", request);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var created = await postResponse.Content.ReadFromJsonAsync<CategoryDto>();
        Assert.NotNull(created);

        var listResponse = await _client.GetAsync("/api/v1/categories");
        listResponse.EnsureSuccessStatusCode();

        var categories = await listResponse.Content.ReadFromJsonAsync<List<CategoryDto>>();
        Assert.Contains(categories!, c => c.Id == created!.Id && c.Name == "Electronics");
    }
}
