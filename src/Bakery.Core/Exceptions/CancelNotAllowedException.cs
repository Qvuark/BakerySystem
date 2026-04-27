namespace Bakery.Core.Exceptions;

public class CancelNotAllowedException(string reason)
    : DomainException($"Cannot cancel order: {reason}") { }
