using ElectronicStore.Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Accounts;

/// <summary>
/// Checked before saving, so a taken value is a clear 400 instead of a unique-index failure.
/// The id passed in is the record being edited, which may keep its own value.
/// </summary>
internal static class AccountUniqueness
{
    public static Task<bool> IsEmailTakenAsync(
        this IAppDbContext db, string email, int? accountId, CancellationToken cancellationToken) =>
        db.Accounts.AnyAsync(a => a.Email == email && a.AccountId != accountId, cancellationToken);

    public static Task<bool> IsUsernameTakenAsync(
        this IAppDbContext db, string username, CancellationToken cancellationToken) =>
        db.Accounts.AnyAsync(a => a.Username == username, cancellationToken);

    public static Task<bool> IsCustomerPhoneTakenAsync(
        this IAppDbContext db, string phone, int? customerId, CancellationToken cancellationToken) =>
        db.Customers.AnyAsync(c => c.Phone == phone && c.CustomerId != customerId, cancellationToken);

    public static Task<bool> IsEmployeePhoneTakenAsync(
        this IAppDbContext db, string phone, int? employeeId, CancellationToken cancellationToken) =>
        db.Employees.AnyAsync(e => e.Phone == phone && e.EmployeeId != employeeId, cancellationToken);
}
