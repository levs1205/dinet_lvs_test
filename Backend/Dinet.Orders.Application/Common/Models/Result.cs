namespace Dinet.Orders.Application.Common.Models
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string[]? Errors { get; }

        private Result(bool isSuccess, T? value, string[]? errors)
        {
            IsSuccess = isSuccess;
            Value = value;
            Errors = errors;
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(true, value, null);
        }

        public static Result<T> Failure(params string[] errors)
        {
            return new Result<T>(false, default, errors);
        }
    }

    public class Result
    {
        public bool IsSuccess { get; }
        public string[]? Errors { get; }

        private Result(bool isSuccess, string[]? errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Success()
        {
            return new Result(true, null);
        }

        public static Result Failure(params string[] errors)
        {
            return new Result(false, errors);
        }
    }
}