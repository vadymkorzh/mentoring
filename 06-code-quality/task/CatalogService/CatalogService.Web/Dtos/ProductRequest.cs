using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CatalogService.Web.Dtos;

public class ProductRequest
{
    [JsonRequired]
    [MaxLength(50)]
    public required string Name { get; set; }

    public string? DescriptionHtml { get; set; }

    public string? ImageUri { get; set; }

    [JsonRequired]
    public int CategoryId { get; set; }

    [JsonRequired]
    public decimal Price { get; set; }

    [JsonRequired]
    [Range(1, int.MaxValue)]
    public int Amount { get; set; }
}
