using Bakery.Core.DTOs.Ingredients;
using Bakery.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock(CancellationToken ct = default)
    {
        var ingredients = await inventoryService.GetLowStockAsync(ct);
        return Ok(ingredients);
    }
}