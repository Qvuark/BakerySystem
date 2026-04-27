namespace Bakery.Core.Exceptions;

public class InvalidQuantityException : DomainException
{
    public InvalidQuantityException(string message)
        : base(message) { }
}
