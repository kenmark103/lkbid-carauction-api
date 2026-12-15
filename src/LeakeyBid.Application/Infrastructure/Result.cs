namespace LeakeyBid.Application.Infrastructure;

public readonly record struct Result<T>(T? Value, string? ErrorCode, bool IsSuccess)
{
    public static Result<T> Success(T value) => new(value, null, true);
    public static Result<T> Failure(string errorCode) => new(default, errorCode, false);
}
