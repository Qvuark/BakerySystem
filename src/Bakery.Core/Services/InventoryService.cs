using Bakery.Core.DTOs;
using Bakery.Core.DTOs.Ingredients;
using Bakery.Core.DTOs.Inventory;
using Bakery.Core.Exceptions;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Core.Entities;
using Bakery.Core.Enums;
namespace Bakery.Core.Services;

public class InventoryService(IIngredientRepository ingredientRepository,
 IProductRepository productRepository,
 IInventoryAuditLogRepository inventoryAuditLog,
 IUnitOfWork unitOfWork) : IInventoryService
{
    public async Task<List<IngredientResponse>> GetLowStockAsync(CancellationToken ct = default)
    {
        var ingredients = await ingredientRepository.GetLowStockAsync(ct);
        return ingredients.Select(i => new IngredientResponse
        {
            Id = i.Id,
            Name = i.Name,
            StockQuantity = i.StockQuantity,
            MinStock = i.MinStock,
            PricePerUnit = i.PricePerUnit,
            Unit = i.Unit
        }).ToList();
    }
    public async Task RecalculateAvailabilityAsync(IEnumerable<Guid> ingredientIds, CancellationToken ct = default)
    {
        var products = await productRepository.GetByIngredientIdsWithRecipesAsync(ingredientIds, ct);
        foreach(var product in products)
            product.IsAvailable = product.ProductIngredients.All(pi=>pi.Ingredient.StockQuantity>=pi.Quantity);
    }
    public async Task<SupplyResponse> SupplyAsync(SupplyRequest request, CancellationToken ct = default)
    {
        var ingredients = await ingredientRepository.GetByIdsAsync(request.Items.Select(i=>i.IngredientId), ct);
        if(ingredients.Count!=request.Items.Count)
            throw new NotFoundException($"Ingredients with ID '{string.Join(", ", request.Items.Select(i=>i.IngredientId))}' not found.");
        var items = new List<SupplyItemResponse>();
        var logs = new List<InventoryAuditLog>();
        foreach(var ingredient in ingredients)
        {
            var requestedItem = request.Items.First(i=>i.IngredientId==ingredient.Id);
            var before = ingredient.StockQuantity;
            ingredient.StockQuantity+=requestedItem.Quantity;
            var after = ingredient.StockQuantity;
            items.Add(new SupplyItemResponse
            {
                IngredientId = ingredient.Id,
                Name = ingredient.Name,
                StockBefore = before,
                StockAfter = after
            });
            logs.Add(new InventoryAuditLog
            {
                Id = Guid.NewGuid(),
                IngredientId = ingredient.Id,
                Operation = AuditOperation.Supply,
                QuantityDelta = requestedItem.Quantity,
                StockBefore = before,
                StockAfter = after,
                OrderId = null,
                Note = requestedItem.Note,
                CreatedAt = DateTimeOffset.UtcNow
            });
        }
        await unitOfWork.BeginTransactionAsync(ct);
        try
        {
            await inventoryAuditLog.AddRangeAsync(logs, ct);
            await RecalculateAvailabilityAsync(ingredients.Select(i=>i.Id), ct);
            await unitOfWork.SaveChangesAsync(ct);
            await unitOfWork.CommitAsync(ct);
            return new SupplyResponse { Items = items };
        }
        catch
        {
            await unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
    public async Task<PagedResult<AuditLogResponse>> GetAuditLogAsync(AuditLogFilter filter,
        CancellationToken ct = default)
    {
        var paged = await inventoryAuditLog.GetFilteredAsync(filter, ct);
        var items = paged.Items.Select(log => new AuditLogResponse
        {
            Id = log.Id,
            IngredientId = log.IngredientId,
            IngredientName = log.Ingredient.Name,
            Operation = log.Operation.ToString(),
            QuantityDelta = log.QuantityDelta,
            StockBefore = log.StockBefore,
            StockAfter = log.StockAfter,
            OrderId = log.OrderId,
            Note = log.Note,
            CreatedAt = log.CreatedAt
        }).ToList();
        return new PagedResult<AuditLogResponse>(paged.Total, paged.Page, paged.PageSize, items);
    }

}