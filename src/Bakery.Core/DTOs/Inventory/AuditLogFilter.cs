namespace Bakery.Core.DTOs.Inventory;

public class AuditLogFilter
{
    public Guid? IngredientId{get;set;}
    public Guid? OrderId{get;set;}
    public string? Operation{get;set;}
    public DateTimeOffset? From{get;set;}
    public DateTimeOffset? To{get;set;}
    public int Page{get;set;}=1;
    public int PageSize{get;set;}=10;
}