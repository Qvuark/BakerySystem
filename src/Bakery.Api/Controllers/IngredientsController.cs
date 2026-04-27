using Bakery.Core.DTOs.Ingredients;
using Bakery.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bakery.Api.Controllers;

[ApiController]
[Route("api/ingredients")]
public class IngredientsController(IIngredientService ingredientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<IngredientResponse>>> GetAll(CancellationToken ct=default)
    {
        var result = await ingredientService.GetAllAsync(ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IngredientResponse>> GetById(Guid id, CancellationToken ct=default)
    {
        var result = await ingredientService.GetByIdAsync(id, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<IngredientResponse>> Create([FromBody] CreateIngredientRequest request, CancellationToken ct=default)
    {
        var result = await ingredientService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<IngredientResponse>> Update(Guid id, [FromBody] UpdateIngredientRequest request, CancellationToken ct=default)
    {
        var result = await ingredientService.UpdateAsync(id, request, ct);
        return Ok(result);
    }
}