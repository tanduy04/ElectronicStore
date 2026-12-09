using ElectronicStore.Api.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ElectronicStore.Api.Responses;

public static class ResponseExtensions
{
    /// <summary>Every response, failures included, is an <see cref="ApiResponse{T}"/>.</summary>
    public static IServiceCollection AddApiResponses(this IServiceCollection services)
    {
        // Registered before AddProblemDetails, so it is picked over the default ProblemDetails writers.
        services.AddSingleton<IProblemDetailsWriter, ApiResponseProblemWriter>();
        services.AddProblemDetails();

        // PostConfigure: AddControllers sets its own defaults, which would otherwise win.
        services.PostConfigure<ApiBehaviorOptions>(options =>
        {
            // Empty 4xx results reach UseStatusCodePages, which writes them through ApiResponseProblemWriter.
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(ApiResponse.Fail(
                new ApiError(ApiErrorCodes.ValidationFailed, ToDetails(context.ModelState)),
                "One or more validation errors occurred.",
                context.HttpContext.GetTraceId()));
        });

        return services;
    }

    private static Dictionary<string, string[]> ToDetails(ModelStateDictionary modelState) =>
        modelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .ToDictionary(entry => entry.Key, entry => entry.Value!.Errors.Select(ToMessage).ToArray());

    // Unreadable JSON leaves an exception rather than a message; its text is not for clients.
    private static string ToMessage(ModelError error) =>
        string.IsNullOrEmpty(error.ErrorMessage) ? "The value is invalid." : error.ErrorMessage;
}
