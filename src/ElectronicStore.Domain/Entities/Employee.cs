using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Employee : AuditableEntity
{
    private Employee()
    {
    }

    public int EmployeeId { get; private set; }

    public int AccountId { get; private set; }

    public string? Phone { get; private set; }

    public string? FullName { get; private set; }

    public DateOnly? BirthDate { get; private set; }

    public string? Address { get; private set; }

    public string Position { get; private set; } = null!;

    public decimal Salary { get; private set; }

    public DateOnly HireDate { get; private set; }

    public virtual Account Account { get; private set; } = null!;

    public virtual ICollection<Import> Imports { get; private set; } = new List<Import>();

    public virtual ICollection<Order> Orders { get; private set; } = new List<Order>();

    public static Employee Hire(Account account, string fullName, DateOnly birthDate, string phone, EmployeeJob job)
    {
        var employee = new Employee
        {
            Account = account,
            FullName = Guard.NotBlank(fullName, nameof(fullName)),
            BirthDate = birthDate,
            Phone = Guard.NotBlank(phone, nameof(phone))
        };
        employee.ChangeJob(job);
        return employee;
    }

    /// <summary>Changes made by an admin.</summary>
    public void UpdateByAdmin(string? fullName, string phone, EmployeeJob job)
    {
        FullName = fullName?.Trim();
        Phone = Guard.NotBlank(phone, nameof(phone));
        ChangeJob(job);
    }

    /// <summary>Changes made by the employee.</summary>
    public void UpdateProfile(string? fullName, string phone, string? address, DateOnly? birthDate)
    {
        FullName = fullName?.Trim();
        Phone = Guard.NotBlank(phone, nameof(phone));
        Address = address?.Trim();
        BirthDate = birthDate;
    }

    private void ChangeJob(EmployeeJob job)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(job.Salary, nameof(job.Salary));

        Position = Guard.NotBlank(job.Position, nameof(job.Position));
        Salary = job.Salary;
        HireDate = job.HireDate;
        Address = job.Address?.Trim();
    }
}

/// <summary>What the admin decides about an employee's job.</summary>
public sealed record EmployeeJob(string Position, decimal Salary, DateOnly HireDate, string? Address);
