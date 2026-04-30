using Bakery.Core.DTOs.Ingredients;
using Bakery.Core.DTOs.Inventory;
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
    [HttpPost("supply")]
    public async Task<IActionResult> Supply([FromBody] SupplyRequest request, CancellationToken ct = default)
    {
        var result = await inventoryService.SupplyAsync(request, ct);
        return Ok(result);
    }
    [HttpGet("audit-log")]
    public async Task<IActionResult> GetAuditLog([FromQuery] AuditLogFilter filter, CancellationToken ct = default)
    {
        var result = await inventoryService.GetAuditLogAsync(filter, ct);
        return Ok(result);
    }
}