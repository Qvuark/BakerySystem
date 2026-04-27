namespace Bakery.Core.Exceptions;

public record InsufficientStockItem(
    Guid IngredientId,
    string IngredientName,
    decimal Required,
    decimal Available
);

public class InsufficientStockException : DomainException
{
    public List<InsufficientStockItem> Items { get; }

    public InsufficientStockException(List<InsufficientStockItem> items)
        : base("Insufficient stock for some ingredients")
    {
        Items = items;
    }
}
