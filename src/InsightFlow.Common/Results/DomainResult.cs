namespace InsightFlow.Common.Results;

public class DomainResult
{
    protected DomainResult(bool success, string? message = null, Error? error = null)
    {
        Success = success;
        Message = message;
        Error = error;
    }

    public bool Success { get; init; }

    public string? Message { get; }

    public Error? Error { get; init; }

    public static DomainResult CreateSuccess() => new(true);

    public static DomainResult Failure(Error error, string? message = null) => new(false, message, error);
}

public class DomainResult<T> : DomainResult
{
    protected DomainResult(T? body, bool success, string? message = null, Error? error = null)
        : base(success, message, error)
    {
        Success = success;
        Body = body;
        Error = error;
    }

    public T? Body { get; init; }

    public static DomainResult<T> CreateSuccess(T value, string? message = null) => new(value, true, message);

    public static DomainResult<T> FailureResult(Error error, string? message = null) => new(default, false, message, error);
}