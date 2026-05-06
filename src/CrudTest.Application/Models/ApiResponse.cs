namespace CrudTest.Application.Models;

public sealed class ApiResponse<T>
{
    public required bool Success { get; init; }

    public required string Message { get; init; }

    public T? Data { get; init; }

    public string? TraceId { get; init; }

    public static ApiResponse<T> Ok(T data, string message = "Request completed successfully", string? traceId = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            TraceId = traceId
        };
    }

    public static ApiResponse<T> Error(string message = "Request failed", string? traceId = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = default,
            TraceId = traceId
        };
    }
}
