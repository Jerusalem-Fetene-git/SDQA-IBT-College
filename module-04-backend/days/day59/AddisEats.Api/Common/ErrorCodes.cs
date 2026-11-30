namespace AddisEats.Api.Common;

public static class ErrorCodes
{
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string BadArgument = "BAD_ARGUMENT";
    public const string Forbidden = "FORBIDDEN";
    public const string RestaurantNotFound = "RESTAURANT_NOT_FOUND";
    public const string RestaurantClosed = "RESTAURANT_CLOSED";
    public const string AmountInvalid = "AMOUNT_INVALID";
    public const string PaymentDeclined = "PAYMENT_DECLINED";
    public const string UpstreamDown = "UPSTREAM_DOWN";
    public const string InternalError = "INTERNAL_ERROR";
}