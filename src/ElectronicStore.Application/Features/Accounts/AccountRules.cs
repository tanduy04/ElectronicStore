using FluentValidation;

namespace ElectronicStore.Application.Features.Accounts;

/// <summary>Field rules for accounts, customers and employees, sized to their columns.</summary>
internal static class AccountRules
{
    public const string PasswordMessage =
        "Password must be at least 8 characters and include at least one letter, one number, and one special character";

    public const string PasswordSpecialCharacters = "@$!%*?&";

    private const string PasswordPattern = @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
    private const string PhonePattern = @"^0\d{9}$";

    public static IRuleBuilderOptions<T, string?> Username<T>(this IRuleBuilder<T, string?> rule) =>
        rule.NotEmpty().MaximumLength(50);

    public static IRuleBuilderOptions<T, string?> AccountEmail<T>(this IRuleBuilder<T, string?> rule) =>
        rule.NotEmpty().MaximumLength(256).EmailAddress().WithMessage("Invalid email address");

    public static IRuleBuilderOptions<T, string?> PhoneNumber<T>(this IRuleBuilder<T, string?> rule) =>
        rule.NotEmpty().Matches(PhonePattern).WithMessage("Phone number must be 10 digits starting with 0");

    public static IRuleBuilderOptions<T, string?> StrongPassword<T>(this IRuleBuilder<T, string?> rule) =>
        rule.NotEmpty().Matches(PasswordPattern).WithMessage(PasswordMessage);

    public static IRuleBuilderOptions<T, string?> PersonName<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(200);

    public static IRuleBuilderOptions<T, string?> Address<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(500);
}
