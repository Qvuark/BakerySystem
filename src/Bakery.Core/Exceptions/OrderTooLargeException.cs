namespace Bakery.Core.Exceptions;

public class OrderTooLargeException(string maxItems)
    : DomainException($"Order exceeds maximum of {maxItems} items.") { }
