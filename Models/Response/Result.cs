namespace CafeteriaApi.Models.Response;

public record Result<T>
(
    bool IsSuccess,
    T? Value,
    string? ErrorMessage
)
{
    public static Result<T> Success(T value) => new Result<T>(true, value, null);
    public static Result<T> Fail(string error) => new Result<T>(false, default, error);
}

public record Result
(
    bool IsSuccess,
    string? ErrorMessage
)
{
    public static Result Success() => new Result(true, null);
    public static Result Fail(string error) => new Result(false, error);
}
