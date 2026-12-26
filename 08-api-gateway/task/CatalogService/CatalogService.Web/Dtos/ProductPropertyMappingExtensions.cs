using System.Globalization;
using CatalogService.DAL.Models;

namespace CatalogService.Web.Dtos;

public static class ProductPropertyMappingExtensions
{
    public static List<ProductPropertyDto> ToPropertyDtos(this Product product) =>
    [
        new() { Name = nameof(Product.Name), Value = product.Name },
        new() { Name = nameof(Product.DescriptionHtml), Value = product.DescriptionHtml ?? string.Empty },
        new() { Name = nameof(Product.ImageUri), Value = product.ImageUri ?? string.Empty },
        new() { Name = nameof(Product.CategoryId), Value = product.CategoryId.ToString(CultureInfo.InvariantCulture) },
        new() { Name = nameof(Product.Price), Value = product.Price.ToString(CultureInfo.InvariantCulture) },
        new() { Name = nameof(Product.Amount), Value = product.Amount.ToString(CultureInfo.InvariantCulture) }
    ];
}
