using System.Security.Claims;
using ElectronicStore.Application.Abstractions.Identity;

namespace ElectronicStore.Api.Identity;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    /// <summary>Claim written by TokenService when the access token is issued.</summary>
    public const string AccountIdClaim = "AccountID";

    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int? AccountId =>
        int.TryParse(Principal?.FindFirstValue(AccountIdClaim), out var accountId) ? accountId : null;

    public bool IsInRole(string role) => Principal?.IsInRole(role) == true;
}
