namespace Domain;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? ErrorCode { get; }
    public string? ErrorMessage { get; }

    private Result(bool success, T? value, string? code, string? message)
    {
        IsSuccess = success;
        Value = value;
        ErrorCode = code;
        ErrorMessage = message;
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, null, null);
    }

    public static Result<T> Fail(string message, string code = "invalid")
    {
        return new Result<T>(false, default, code, message);
    }
}
