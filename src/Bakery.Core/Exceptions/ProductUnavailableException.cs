namespace Bakery.Core.Exceptions;

public class ProductUnavailableException(string message) : DomainException(message);
