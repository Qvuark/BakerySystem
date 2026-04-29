using Bakery.Core.DTOs.Orders;
using Bakery.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
    public async Task<IActionResult> PlaceOrderAsync([FromBody] PlaceOrderRequest request, CancellationToken ct = default)
    {
        var response = await _orderService.PlaceOrderAsync(request, ct);
        return Ok(response);
    }
}