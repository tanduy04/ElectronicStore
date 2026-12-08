using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace ElectronicStore.Infrastructure.Payments;

/// <summary>VNPay signs the URL-encoded fields, sorted by name, with HMAC-SHA512.</summary>
public static class VnPaySignature
{
    public const string HashField = "vnp_SecureHash";
    private const string HashTypeField = "vnp_SecureHashType";

    /// <summary><paramref name="baseUrl"/> with the fields and their signature as query string.</summary>
    public static string SignedUrl(string baseUrl, IEnumerable<KeyValuePair<string, string>> fields, string secret)
    {
        var query = QueryOf(fields);
        return $"{baseUrl}?{query}&{HashField}={Sign(query, secret)}";
    }

    /// <summary>Whether <paramref name="fields"/> carry a signature made with <paramref name="secret"/>.</summary>
    public static bool IsValid(IReadOnlyDictionary<string, string> fields, string secret)
    {
        if (!fields.TryGetValue(HashField, out var hash))
            return false;

        var signed = fields.Where(f => f.Key is not (HashField or HashTypeField));
        var expected = Sign(QueryOf(signed), secret);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(hash.ToLowerInvariant()));
    }

    private static string QueryOf(IEnumerable<KeyValuePair<string, string>> fields) => string.Join('&', fields
        .Where(f => !string.IsNullOrEmpty(f.Value))
        .OrderBy(f => f.Key, StringComparer.Ordinal)
        .Select(f => $"{WebUtility.UrlEncode(f.Key)}={WebUtility.UrlEncode(f.Value)}"));

    private static string Sign(string data, string secret) => Convert.ToHexString(
        HMACSHA512.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(data))).ToLowerInvariant();
}
