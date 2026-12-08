using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

/// <summary>A buyer: a registered member, or a guest known only by phone number.</summary>
public class Customer : AuditableEntity
{
    private Customer()
    {
    }

    public int CustomerId { get; private set; }

    public int? AccountId { get; private set; }

    public string? FullName { get; private set; }

    public string Phone { get; private set; } = null!;

    public int Point { get; private set; }

    public string? Address { get; private set; }

    public DateOnly? BirthDate { get; private set; }

    public byte? Gender { get; private set; }

    public virtual Account? Account { get; private set; }

    public virtual ICollection<Order> Orders { get; private set; } = new List<Order>();

    public virtual ICollection<Payment> Payments { get; private set; } = new List<Payment>();

    public void AddPoints(int points)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(points, nameof(points));
        Point += points;
    }

    public void SpendPoints(int points)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(points, nameof(points));
        if (points > Point)
            throw new InvalidOperationException($"The customer has only {Point} points.");

        Point -= points;
    }

    /// <summary>A shopper who checks out without an account.</summary>
    public static Customer CreateGuest(string? fullName, string phone, string? address) => new()
    {
        FullName = fullName?.Trim(),
        Phone = Guard.NotBlank(phone, nameof(phone)),
        Address = address?.Trim()
    };

    /// <summary>A new member whose phone number has never ordered as a guest.</summary>
    public static Customer Register(Account account, string fullName, string phone) => new()
    {
        Account = account,
        FullName = Guard.NotBlank(fullName, nameof(fullName)),
        Phone = Guard.NotBlank(phone, nameof(phone))
    };

    /// <summary>A guest signs up with the phone number they ordered with and keeps their history.</summary>
    public void LinkAccount(Account account, string fullName)
    {
        if (AccountId is not null || Account is not null)
            throw new InvalidOperationException("The customer already has an account.");

        Account = account;
        FullName = Guard.NotBlank(fullName, nameof(fullName));
    }

    /// <summary>Changes made by staff.</summary>
    public void UpdateContact(string? fullName, string phone, string? address)
    {
        FullName = fullName?.Trim();
        Phone = Guard.NotBlank(phone, nameof(phone));
        Address = address?.Trim();
    }

    /// <summary>Changes made by the customer.</summary>
    public void UpdateProfile(string fullName, string phone, string address, DateOnly birthDate, byte gender)
    {
        FullName = Guard.NotBlank(fullName, nameof(fullName));
        Phone = Guard.NotBlank(phone, nameof(phone));
        Address = Guard.NotBlank(address, nameof(address));
        BirthDate = birthDate;
        Gender = gender;
    }
}
