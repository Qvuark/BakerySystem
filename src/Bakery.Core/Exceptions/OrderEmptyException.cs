namespace Bakery.Core.Exceptions;

public class OrderEmptyException : DomainException
{
    public OrderEmptyException()
        : base("Order cannot be empty") { }
}
