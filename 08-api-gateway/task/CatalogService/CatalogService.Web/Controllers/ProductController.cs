using Asp.Versioning;
using CatalogService.BLL.Exceptions;
using CatalogService.BLL.Services;
using CatalogService.Web.Authorization;
using CatalogService.Web.Caching;
using CatalogService.Web.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace CatalogService.Web.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[Authorize]
public class ProductController(ProductService productService) : ControllerBase
{
    private readonly ProductService _productService = productService;

    [HttpGet]
    [OutputCache(PolicyName = CachePolicies.EntityList)]
    public async Task<ActionResult<PagedResultDto<ProductDto>>> List(int page = 1, int pageSize = 20, int? categoryId = null)
    {
        var result = await _productService.ListAsync(page, pageSize, categoryId);

        return Ok(result.ToDto(p => p.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        try
        {
            var product = await _productService.GetAsync(id);

            return Ok(product.ToDto());
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("{id:int}/properties")]
    public async Task<ActionResult<IEnumerable<ProductPropertyDto>>> GetProperties(int id)
    {
        try
        {
            var product = await _productService.GetAsync(id);

            return Ok(product.ToPropertyDtos());
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<ActionResult<ProductDto>> Add(ProductRequest request)
    {
        var product = await _productService.AddAsync(request.ToEntity());
        var dto = product.ToDto();
        ApiVersion? version = HttpContext.Features.Get<IApiVersioningFeature>()?.RequestedApiVersion;
        string basePath = $"/api/v{version}/products";
        dto.Links =
        [
            new LinkDto { Rel = "self", Href = $"{basePath}/{dto.Id}", Method = "GET" },
            new LinkDto { Rel = "update", Href = $"{basePath}/{dto.Id}", Method = "PUT" },
            new LinkDto { Rel = "delete", Href = $"{basePath}/{dto.Id}", Method = "DELETE" },
            new LinkDto { Rel = "collection", Href = basePath, Method = "GET" }
        ];

        return Created($"{basePath}/{dto.Id}", dto);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Update(int id, ProductRequest request)
    {
        try
        {
            await _productService.UpdateAsync(request.ToEntity(id));

            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _productService.DeleteAsync(id);

            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}
