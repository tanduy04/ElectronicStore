using ElectronicStore.Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Orders;

internal static class OrderRecipients
{
    /// <summary>Email of the member who placed the order; null for guests without an account.</summary>
    public static Task<string?> FindMemberEmailAsync(this IAppDbContext db, string orderCode, CancellationToken cancellationToken) =>
        db.Orders
            .IgnoreQueryFilters()
            .Where(o => o.OrderCode == orderCode && o.Customer.Account != null)
            .Select(o => o.Customer.Account!.Email)
            .FirstOrDefaultAsync(cancellationToken);
}
