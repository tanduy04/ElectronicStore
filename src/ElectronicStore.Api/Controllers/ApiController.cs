using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

/// <summary>Base for controllers that hand requests to use cases and turn their results into HTTP responses.</summary>
[ApiController]
public abstract class ApiController(ISender sender) : ControllerBase
{
    protected const int DefaultPageSize = 20;

    protected ISender Sender { get; } = sender;

    protected IActionResult FromResult<TValue>(Result<TValue> result) =>
        result.IsSuccess ? Ok(result.Value) : Problem(result.Error);

    /// <summary>For endpoints whose clients expect the value wrapped in another body.</summary>
    protected IActionResult FromResult<TValue>(Result<TValue> result, Func<TValue, object> toBody) =>
        result.IsSuccess ? Ok(toBody(result.Value)) : Problem(result.Error);

    protected IActionResult FromResult(Result result) =>
        result.IsSuccess ? NoContent() : Problem(result.Error);

    /// <summary>For endpoints whose clients expect a confirmation text rather than an empty response.</summary>
    protected IActionResult FromResult(Result result, string successMessage) =>
        result.IsSuccess ? Ok(successMessage) : Problem(result.Error);

    /// <summary>For endpoints whose clients expect a body describing what was done.</summary>
    protected IActionResult FromResult(Result result, Func<object> toBody) =>
        result.IsSuccess ? Ok(toBody()) : Problem(result.Error);

    protected IActionResult Problem(Error error)
    {
        var problem = ProblemDetailsFactory.CreateProblemDetails(
            HttpContext, StatusCodeOf(error.Type), detail: error.Message);
        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = problem.Status,
            ContentTypes = { "application/problem+json" }
        };
    }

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
