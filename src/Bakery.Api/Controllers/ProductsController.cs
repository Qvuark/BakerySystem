using Bakery.Core.DTOs.Products;
using Bakery.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] bool? isAvailable = null,
        CancellationToken ct = default
    )
    {
        var products = await productService.GetAllAsync(isAvailable, ct);
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await productService.GetByIdAsync(id, ct);
        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        CreateProductRequest request,
        CancellationToken ct = default
    )
    {
        var product = await productService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken ct = default
    )
    {
        var product = await productService.UpdateAsync(id, request, ct);
        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await productService.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("{id}/cost")]
    public async Task<IActionResult> GetCostAsync(Guid id, CancellationToken ct = default)
    {
        var cost = await productService.GetCostAsync(id, ct);
        return Ok(cost);
    }
}
