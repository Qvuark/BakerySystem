using Bakery.Core.DTOs.PromoCodes;
using Bakery.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("api/promo-codes")]
public class PromoCodeController(IPromoCodeService promoCodeService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var promoCodes = await promoCodeService.GetAllAsync(ct);
        return Ok(promoCodes);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePromoCodeRequest request,CancellationToken ct)
    {
        var promoCode = await promoCodeService.CreateAsync(request,ct);
        return CreatedAtAction(nameof(GetAll), new { id = promoCode.Id }, promoCode);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id,CancellationToken ct)
    {
        await promoCodeService.DeleteAsync(id,ct);
        return NoContent();
    }
    [HttpPost("validate")]
    public async Task<IActionResult> Validate([FromBody] ValidatePromoCodeRequest request,CancellationToken ct)
    {
        var result = await promoCodeService.ValidateAsync(request.Code,ct);
        return Ok(result);
    }
}