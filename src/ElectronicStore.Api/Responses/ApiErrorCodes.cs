namespace ElectronicStore.Api.Responses;

/// <summary>Codes of failures raised by the framework rather than by a use case.</summary>
public static class ApiErrorCodes
{
    public const string ValidationFailed = "Validation.Failed";
    public const string Concurrency = "Concurrency.Conflict";
    public const string RateLimitExceeded = "RateLimit.Exceeded";

    public static string ForStatus(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "Request.Invalid",
        StatusCodes.Status401Unauthorized => "Auth.Unauthenticated",
        StatusCodes.Status403Forbidden => "Auth.Forbidden",
        StatusCodes.Status404NotFound => "Request.NotFound",
        StatusCodes.Status405MethodNotAllowed => "Request.MethodNotAllowed",
        StatusCodes.Status415UnsupportedMediaType => "Request.UnsupportedMediaType",
        StatusCodes.Status429TooManyRequests => RateLimitExceeded,
        >= StatusCodes.Status500InternalServerError => "Server.Error",
        _ => "Request.Failed"
    };
}
