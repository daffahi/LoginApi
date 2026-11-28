namespace LoginApi.Application.Common
{
    public enum ErrorType
    {
        None,
        Validation,
        Conflict,
        Unauthorized
    }

    public class Result<T>
    {
        public bool IsSuccess { get; private init; }
        public T? Value { get; private init; }
        public string? Error{ get; private init; }
        public ErrorType ErrorType { get; private init; }

        public static Result<T> Success(T value) => new()
        {
            IsSuccess = true,
            Value = value
        };

        public static Result<T> Failure(string error, ErrorType errorType) => new()
        {
            IsSuccess = false,
            Error = error,
            ErrorType = errorType
        };
    }
}
