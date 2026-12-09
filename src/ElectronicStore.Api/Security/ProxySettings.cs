using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Sockets;
using IPNetwork = Microsoft.AspNetCore.HttpOverrides.IPNetwork;

namespace ElectronicStore.Api.Security;

/// <summary>
/// Reverse proxies whose <c>X-Forwarded-For</c>/<c>X-Forwarded-Proto</c> headers are trusted. Anyone else could
/// fake their IP with them, so only list proxies you run. Loopback is always trusted.
/// </summary>
public sealed class ProxySettings : IValidatableObject
{
    public const string SectionName = "ForwardedHeaders";

    /// <summary>Single proxy addresses, e.g. <c>10.0.0.5</c>.</summary>
    public string[] KnownProxies { get; init; } = [];

    /// <summary>Proxy networks in CIDR form, e.g. <c>172.18.0.0/16</c>.</summary>
    public string[] KnownNetworks { get; init; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var proxy in KnownProxies.Where(p => !IPAddress.TryParse(p, out _)))
            yield return new ValidationResult($"'{proxy}' is not an IP address.", [nameof(KnownProxies)]);

        foreach (var network in KnownNetworks.Where(n => TryParseNetwork(n) is null))
            yield return new ValidationResult($"'{network}' is not a CIDR network.", [nameof(KnownNetworks)]);
    }

    internal static IPNetwork? TryParseNetwork(string cidr)
    {
        var parts = cidr.Split('/');
        return parts.Length == 2
               && IPAddress.TryParse(parts[0], out var prefix)
               && int.TryParse(parts[1], out var length)
               && length >= 0 && length <= (prefix.AddressFamily == AddressFamily.InterNetwork ? 32 : 128)
            ? new IPNetwork(prefix, length)
            : null;
    }
}
