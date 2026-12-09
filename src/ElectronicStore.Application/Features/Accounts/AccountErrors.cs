using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Accounts;

internal static class AccountErrors
{
    public static readonly Error NotFound = Error.NotFound("Account.NotFound", "Account not found!");

    public static readonly Error EmailTaken = Error.Validation("Account.EmailTaken", "Email already exists");

    public static readonly Error UsernameTaken = Error.Validation("Account.UsernameTaken", "Username already exists");

    public static readonly Error PhoneTaken = Error.Validation("Account.PhoneTaken", "Phone number already exists");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Auth.InvalidCredentials", "Incorrect username or password");

    public static readonly Error Deactivated = Error.Unauthorized("Auth.AccountDeactivated", "Account is deactivated");

    public static readonly Error InvalidRefreshToken =
        Error.Unauthorized("Auth.InvalidRefreshToken", "Invalid refresh token");

    public static readonly Error IncorrectOldPassword =
        Error.Validation("Auth.IncorrectOldPassword", "Incorrect old password");

    public static readonly Error InvalidResetToken =
        Error.Validation("Auth.InvalidResetToken", "The password reset link is invalid or has expired.");
}
