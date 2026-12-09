namespace ElectronicStore.Api.Responses;

/// <summary>
/// Why a request failed: a stable <paramref name="Code"/> for the client to branch on and, when the input was
/// invalid, the messages per field in <paramref name="Details"/>.
/// </summary>
public sealed record ApiError(string Code, IDictionary<string, string[]>? Details = null);
