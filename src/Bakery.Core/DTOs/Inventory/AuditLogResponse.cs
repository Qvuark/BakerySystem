namespace Bakery.Core.DTOs.Inventory;

public class AuditLogResponse
{
    public Guid Id{get;set;}
    public Guid IngredientId{get;set;}
    public Guid? OrderId{get;set;}
    public string IngredientName{get;set;} = default!;
    public string Operation{get;set;} = default!;
    public decimal QuantityDelta{get;set;}
    public decimal StockBefore{get;set;}
    public decimal StockAfter{get;set;}
    public DateTimeOffset CreatedAt{get;set;}
    public string? Note{get;set;}

    


}