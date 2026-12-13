namespace AddisEats.Api.Notifications;

public record Result<T>(
    bool IsSuccess,
    T? Value,
    string? ErrorCode,
    string? ErrorMessage,
    bool IsTransient = false)
{
    public static Result<T> Ok(T value) =>
        new(true, value, null, null, false);

    public static Result<T> Fail(string code, string message, bool isTransient = false) =>
        new(false, default, code, message, isTransient);
}