using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Employees;

public sealed record EmployeeResponse(
    int EmployeeId,
    string? FullName,
    string? Address,
    string Position,
    decimal Salary,
    DateOnly HireDate,
    DateOnly? BirthDate,
    string? Phone,
    string Email,
    bool IsActive,
    string ImageUrl);

/// <summary>The employee's own profile.</summary>
public sealed record EmployeeProfileResponse(
    string RoleName,
    int EmployeeId,
    string? FullName,
    string? Address,
    string Position,
    decimal Salary,
    DateOnly HireDate,
    DateOnly? BirthDate,
    string? Phone,
    string Email,
    bool IsActive,
    string ImageUrl);

/// <summary>The columns every employee response is built from, read in one query.</summary>
internal sealed record EmployeeRow(
    int EmployeeId,
    string? FullName,
    string? Address,
    string Position,
    decimal Salary,
    DateOnly HireDate,
    DateOnly? BirthDate,
    string? Phone,
    string Email,
    bool IsActive,
    string? Avatar,
    string RoleName);

internal static class EmployeeMappings
{
    public static IQueryable<EmployeeRow> ToRows(this IQueryable<Employee> employees) => employees
        .AsNoTracking()
        .Select(e => new EmployeeRow(
            e.EmployeeId,
            e.FullName,
            e.Address,
            e.Position,
            e.Salary,
            e.HireDate,
            e.BirthDate,
            e.Phone,
            e.Account.Email,
            e.Account.IsActive,
            e.Account.Avatar,
            e.Account.Role.RoleName));

    public static EmployeeResponse ToResponse(this EmployeeRow row, IImageStorage images) => new(
        row.EmployeeId, row.FullName, row.Address, row.Position, row.Salary, row.HireDate, row.BirthDate,
        row.Phone, row.Email, row.IsActive, images.GetUrl(ImageFolder.Avatars, row.Avatar));

    public static EmployeeProfileResponse ToProfileResponse(this EmployeeRow row, IImageStorage images) => new(
        row.RoleName, row.EmployeeId, row.FullName, row.Address, row.Position, row.Salary, row.HireDate,
        row.BirthDate, row.Phone, row.Email, row.IsActive, images.GetUrl(ImageFolder.Avatars, row.Avatar));
}
