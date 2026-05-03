using Bakery.Core.DTOs.Orders;
using Bakery.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    [EnableRateLimiting("place-order")]
    public async Task<IActionResult> PlaceOrderAsync([FromBody] PlaceOrderRequest request, CancellationToken ct = default)
    {
        var response = await _orderService.PlaceOrderAsync(request, ct);
        return Ok(response);
    }
    [HttpGet]
    public async Task<IActionResult> GetOrdersAsync([FromQuery] OrderFilter filter, CancellationToken ct = default)
    {
        var paged = await _orderService.GetOrdersAsync(filter, ct);
        return Ok(paged);
    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderByIdAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orderService.GetOrderByIdAsync(id, ct);
        return Ok(order);
    }
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatusAsync(Guid id, [FromBody] ChangeStatusRequest request, CancellationToken ct = default)
    {
        var response = await _orderService.ChangeStatusAsync(id, request, ct);
        return Ok(response);
    }
    [HttpPost("{id:guid}/cancel")]
    [EnableRateLimiting("place-order")]
    public async Task<IActionResult> CancelOrderAsync(Guid id, CancellationToken ct = default)
    {
        var response = await _orderService.CancelOrderAsync(id, ct);
        return Ok(response);
    }
}