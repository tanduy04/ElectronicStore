using ElectronicStore.Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Accounts;

internal static class AccountSessions
{
    /// <summary>Removes every refresh token of the account, so each device has to log in again.</summary>
    public static async Task RevokeSessionsAsync(this IAppDbContext db, int accountId, CancellationToken cancellationToken)
    {
        var tokens = await db.AccountTokens.Where(t => t.AccountId == accountId).ToListAsync(cancellationToken);
        db.AccountTokens.RemoveRange(tokens);
    }
}
