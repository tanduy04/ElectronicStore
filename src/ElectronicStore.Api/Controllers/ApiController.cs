using ElectronicStore.Api.Common;
using ElectronicStore.Api.Responses;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

/// <summary>
/// Base for controllers that hand requests to use cases. Every response is an <see cref="ApiResponse{T}"/>.
/// </summary>
[ApiController]
public abstract class ApiController(ISender sender) : ControllerBase
{
    protected const int DefaultPageSize = 20;

    protected ISender Sender { get; } = sender;

    protected IActionResult Success<T>(T data, string? message = null) =>
        Ok(ApiResponse.Ok(data, message, HttpContext.GetTraceId()));

    /// <summary>For actions that only confirm what was done.</summary>
    protected IActionResult Success(string message) =>
        Ok(ApiResponse.Ok(message, HttpContext.GetTraceId()));

    protected IActionResult FromResult<TValue>(Result<TValue> result, string? message = null) =>
        result.IsSuccess ? Success(result.Value, message) : Failure(result.Error);

    /// <summary>For results whose value is shaped differently for the client.</summary>
    protected IActionResult FromResult<TValue, TData>(
        Result<TValue> result, Func<TValue, TData> toData, string? message = null) =>
        result.IsSuccess ? Success(toData(result.Value), message) : Failure(result.Error);

    protected IActionResult FromResult(Result result, string message) =>
        result.IsSuccess ? Success(message) : Failure(result.Error);

    protected IActionResult Failure(Error error) =>
        StatusCode(StatusCodeOf(error.Type),
            ApiResponse.Fail(new ApiError(error.Code), error.Message, HttpContext.GetTraceId()));

    private static int StatusCodeOf(ErrorType type) => type switch
    {
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.Unavailable => StatusCodes.Status503ServiceUnavailable,
        _ => StatusCodes.Status400BadRequest
    };
}
