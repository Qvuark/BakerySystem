namespace Bakery.Core.Exceptions;

public class ProductUnavailableException : DomainException
{
    public ProductUnavailableException(string productName)
        : base($"Product '{productName}' is unavailable.") { }
}
