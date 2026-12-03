using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Customers;

internal static class CustomerErrors
{
    public static readonly Error NotFound = Error.NotFound("Customer.NotFound", "Customer not found.");

    public static readonly Error NoMatch =
        Error.NotFound("Customer.NoMatch", "No customers found with this phone number.");

    public static readonly Error NotYours = Error.Forbidden(
        "Customer.Forbidden", "You are not authorized to access this customer's information.");
}
