using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Employee : AuditableEntity
{
    public int EmployeeId { get; set; }

    public int AccountId { get; set; }

    public string? Phone { get; set; }

    public string? FullName { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string? Address { get; set; }

    public string Position { get; set; } = null!;

    public decimal Salary { get; set; }

    public DateOnly HireDate { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<Import> Imports { get; set; } = new List<Import>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
