using System.Security.Claims;
using ElectronicStore.Application.Abstractions.Identity;

namespace ElectronicStore.Api.Identity;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int? AccountId =>
        int.TryParse(Principal?.FindFirstValue(AppClaimTypes.AccountId), out var accountId) ? accountId : null;

    public bool IsInRole(string role) => Principal?.IsInRole(role) == true;
}
