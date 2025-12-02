namespace NorthWind.Application.Common.Models
{
    public class ApiResult<T>
    {
        public bool Succeeded { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public IEnumerable<string>? Errors { get; set; }

        public static ApiResult<T> Success(T data, string? message = null)
            => new() { Succeeded = true, Data = data, Message = message };

        public static ApiResult<T> Failure(IEnumerable<string> errors, string? message = null)
            => new() { Succeeded = false, Errors = errors, Message = message };
    }
}