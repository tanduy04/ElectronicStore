using System.Diagnostics;

namespace ElectronicStore.Api.Common;

public static class HttpContextExtensions
{
    /// <summary>The id returned in error responses and stored with audit log entries.</summary>
    public static string GetTraceId(this HttpContext httpContext) =>
        Activity.Current?.Id ?? httpContext.TraceIdentifier;
}
