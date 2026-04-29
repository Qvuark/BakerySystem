namespace Bakery.Core.Exceptions;

public class PromoCodeException(string code) : DomainException(code)
{
    public string Code { get; } = code;
}