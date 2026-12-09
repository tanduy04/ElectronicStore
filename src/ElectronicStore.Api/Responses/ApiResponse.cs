namespace ElectronicStore.Api.Responses;

/// <summary>
/// The body of every API response. <see cref="Success"/> tells success from failure; <see cref="Data"/> holds the
/// result, <see cref="Message"/> a text to show the user and <see cref="Error"/> why the request failed.
/// </summary>
public sealed record ApiResponse<T>(bool Success, T? Data, string? Message, ApiError? Error, string TraceId);

/// <summary>Builds <see cref="ApiResponse{T}"/> bodies.</summary>
public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T data, string? message, string traceId) =>
        new(true, data, message, null, traceId);

    public static ApiResponse<object> Ok(string message, string traceId) =>
        new(true, null, message, null, traceId);

    public static ApiResponse<object> Fail(ApiError error, string message, string traceId) =>
        new(false, null, message, error, traceId);
}
