using System.Globalization;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Customers;

/// <summary>A customer in staff lists; guests have no email, status or picture.</summary>
public sealed record CustomerResponse(
    int CustomerId,
    string? FullName,
    string? Address,
    byte? Gender,
    DateOnly? BirthDate,
    string Phone,
    int Point,
    string? Email,
    bool? IsActive,
    string? ImageUrl);

/// <summary>One customer, with the birth date as dd/MM/yyyy.</summary>
public sealed record CustomerDetailResponse(
    int CustomerId,
    string? FullName,
    string? Address,
    byte? Gender,
    string? BirthDate,
    string Phone,
    string? Email,
    bool? IsActive,
    int Point,
    string? ImageUrl);

/// <summary>The customer's own profile, with the birth date as dd/MM/yyyy.</summary>
public sealed record CustomerProfileResponse(
    string RoleName,
    int CustomerId,
    string? FullName,
    string? Address,
    byte? Gender,
    string? BirthDate,
    string Phone,
    string? Email,
    int Point,
    bool? IsActive,
    string? ImageUrl);

/// <summary>The columns every customer response is built from, read in one query.</summary>
internal sealed record CustomerRow(
    int CustomerId,
    string? FullName,
    string? Address,
    byte? Gender,
    DateOnly? BirthDate,
    string Phone,
    int Point,
    string? Email,
    bool? IsActive,
    string? Avatar,
    string? RoleName);

internal static class CustomerMappings
{
    private const string DateFormat = "dd/MM/yyyy";

    public static IQueryable<CustomerRow> ToRows(this IQueryable<Customer> customers) => customers
        .AsNoTracking()
        .Select(c => new CustomerRow(
            c.CustomerId,
            c.FullName,
            c.Address,
            c.Gender,
            c.BirthDate,
            c.Phone,
            c.Point,
            c.Account != null ? c.Account.Email : null,
            c.Account != null ? c.Account.IsActive : null,
            c.Account != null ? c.Account.Avatar : null,
            c.Account != null ? c.Account.Role.RoleName : null));

    public static CustomerResponse ToResponse(this CustomerRow row, IImageStorage images) => new(
        row.CustomerId, row.FullName, row.Address, row.Gender, row.BirthDate, row.Phone, row.Point,
        row.Email, row.IsActive, AvatarUrl(row, images));

    public static CustomerDetailResponse ToDetailResponse(this CustomerRow row, IImageStorage images) => new(
        row.CustomerId, row.FullName, row.Address, row.Gender, FormatDate(row.BirthDate), row.Phone,
        row.Email, row.IsActive, row.Point, AvatarUrl(row, images));

    public static CustomerProfileResponse ToProfileResponse(this CustomerRow row, IImageStorage images) => new(
        row.RoleName!, row.CustomerId, row.FullName, row.Address, row.Gender, FormatDate(row.BirthDate), row.Phone,
        row.Email, row.Point, row.IsActive, AvatarUrl(row, images));

    /// <summary>Guests have no account, so no picture either.</summary>
    private static string? AvatarUrl(CustomerRow row, IImageStorage images) =>
        row.Avatar is null ? null : images.GetUrl(ImageFolder.Avatars, row.Avatar);

    private static string? FormatDate(DateOnly? date) => date?.ToString(DateFormat, CultureInfo.InvariantCulture);
}
