namespace Bakery.Core.Exceptions;

public class PromoCodeException : DomainException                
{
    public string Code { get; }
    public PromoCodeException(string code, string message) : base(message)
    {
        Code = code;
    }
}