using FluentValidation;

namespace ElectronicStore.Application.Features.Suppliers;

/// <summary>Field rules shared by create and update, sized to the Suppliers columns.</summary>
internal static class SupplierValidation
{
    public static void NameRules<T>(this IRuleBuilder<T, string?> rule) => rule.NotEmpty().MaximumLength(255);

    public static void PhoneRules<T>(this IRuleBuilder<T, string?> rule) =>
        rule.NotEmpty().MaximumLength(10).Matches("^[0-9]+$").WithMessage("'{PropertyName}' must contain digits only.");

    public static void AddressRules<T>(this IRuleBuilder<T, string?> rule) => rule.NotEmpty().MaximumLength(100);
}
