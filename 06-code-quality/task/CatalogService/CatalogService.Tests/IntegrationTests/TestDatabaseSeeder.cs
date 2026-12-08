using CatalogService.DAL.Models;
using CatalogService.Infrastructure.EfCore;

namespace CatalogService.Tests.IntegrationTests;

/// <summary>
/// Seeds the minimum data the integration tests assume - a category with Id 1, which every
/// product-creation test references via ProductRequest.CategoryId.
/// </summary>
public static class TestDatabaseSeeder
{
    public static void SeedBaseCategory(CatalogDbContext context)
    {
        if (context.Categories.Any())
        {
            return;
        }

        context.Categories.Add(new Category { Name = "Test Category" });
        context.SaveChanges();
    }
}
