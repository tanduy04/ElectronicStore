using ElectronicStore.Api.Common;
using Microsoft.AspNetCore.WebUtilities;

namespace ElectronicStore.Api.Responses;

/// <summary>
/// Writes the failures the framework produces (unhandled exceptions, 401/403, unknown routes, rate limiting)
/// as an <see cref="ApiResponse{T}"/>, so every error has the same shape as the ones returned by controllers.
/// </summary>
internal sealed class ApiResponseProblemWriter : IProblemDetailsWriter
{
    public bool CanWrite(ProblemDetailsContext context) => true;

    public ValueTask WriteAsync(ProblemDetailsContext context)
    {
        var http = context.HttpContext;
        var problem = context.ProblemDetails;
        var status = problem.Status ?? http.Response.StatusCode;

        var code = problem.Extensions.TryGetValue("code", out var value) && value is string known
            ? known
            : ApiErrorCodes.ForStatus(status);
        var details = (problem as HttpValidationProblemDetails)?.Errors;
        var message = problem.Detail ?? problem.Title ?? ReasonPhrases.GetReasonPhrase(status);

        http.Response.StatusCode = status;
        var body = ApiResponse.Fail(new ApiError(code, details), message, http.GetTraceId());
        return new ValueTask(http.Response.WriteAsJsonAsync(body, http.RequestAborted));
    }
}
