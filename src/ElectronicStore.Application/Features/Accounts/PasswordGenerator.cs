using System.Security.Cryptography;

namespace ElectronicStore.Application.Features.Accounts;

/// <summary>Random passwords that pass <see cref="AccountRules.StrongPassword{T}"/>, for emailing to users.</summary>
internal static class PasswordGenerator
{
    private const int Length = 12;
    private const string Letters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";
    private const string All = Letters + Digits + AccountRules.PasswordSpecialCharacters;

    public static string Generate()
    {
        // One of each required kind, the rest from every kind, then shuffled so their places vary.
        var password = new char[Length];
        password[0] = Pick(Letters);
        password[1] = Pick(Digits);
        password[2] = Pick(AccountRules.PasswordSpecialCharacters);
        for (var i = 3; i < Length; i++)
            password[i] = Pick(All);

        RandomNumberGenerator.Shuffle(password.AsSpan());
        return new string(password);
    }

    private static char Pick(string characters) => characters[RandomNumberGenerator.GetInt32(characters.Length)];
}
