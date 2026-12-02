using ElectronicStore.Api.Common;
using ElectronicStore.Application.Abstractions.Auditing;
using ElectronicStore.Application.Abstractions.Identity;

namespace ElectronicStore.Api.Identity;

/// <remarks>
/// Behind a reverse proxy the remote address is the proxy's until forwarded headers are enabled.
/// </remarks>
public sealed class HttpAuditContext(IHttpContextAccessor httpContextAccessor, ICurrentUser currentUser) : IAuditContext
{
    public int? UserId => currentUser.AccountId;

    public string? IpAddress => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? TraceId => httpContextAccessor.HttpContext?.GetTraceId();
}
