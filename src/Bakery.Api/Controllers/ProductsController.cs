using Bakery.Core.DTOs.Products;
using Bakery.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService productService, IWebHostEnvironment env) : ControllerBase
{
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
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

    [HttpGet("{id}/ingredients")]
    public async Task<IActionResult> GetRecipeAsync(Guid id, CancellationToken ct = default)
    {
        var recipe = await productService.GetRecipeAsync(id, ct);
        return Ok(recipe);
    }

    [HttpPost("{id}/ingredients")]
    public async Task<IActionResult> AddRecipeItemAsync(Guid id, [FromBody] AddRecipeItemRequest request,CancellationToken ct = default)
    {
        var recipeItem = await productService.UpsertRecipeItemAsync(id, request, ct);
        return Ok(recipeItem);
    }

    [HttpDelete("{id}/ingredients/{ingredientId}")]
    public async Task<IActionResult> RemoveRecipeItemAsync(Guid id, Guid ingredientId, CancellationToken ct = default)
    {
        await productService.DeleteRecipeItemAsync(id, ingredientId, ct);
        return NoContent();
    }

    [HttpPost("{id}/image")]
    public async Task<IActionResult> UploadImageAsync(Guid id, IFormFile file, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "No file provided." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(ext))
            return BadRequest(new { message = "Only .jpg, .jpeg, .png, .webp allowed." });

        var uploadsDir = Path.Combine(env.WebRootPath, "images", "products");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{id}{ext}";
        var filePath = Path.Combine(uploadsDir, fileName);
        await using var stream = System.IO.File.Create(filePath);
        await file.CopyToAsync(stream, ct);

        var imageUrl = $"/images/products/{fileName}";
        var response = await productService.UpdateImageUrlAsync(id, imageUrl, ct);
        return Ok(response);
    }
}
