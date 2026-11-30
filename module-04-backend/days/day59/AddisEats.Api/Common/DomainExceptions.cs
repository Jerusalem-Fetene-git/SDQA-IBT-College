namespace AddisEats.Api.Common;

public class NotFoundException : Exception
{
    public string Code { get; }

    public NotFoundException(string code, string message) : base(message)
    {
        Code = code;
    }
}

public class PaymentDeclinedException : Exception
{
    public PaymentDeclinedException(string message) : base(message) { }
}

public class GatewayUnreachableException : Exception
{
    public GatewayUnreachableException(string message) : base(message) { }
}