namespace ElectronicStore.Application.Abstractions.Storage;

/// <summary>An uploaded image, independent of the web framework that received it.</summary>
/// <param name="FileName">Name on the client's machine; only its extension is used.</param>
/// <param name="Length">Size in bytes.</param>
/// <param name="OpenReadStream">Opens the content; every call starts from the beginning.</param>
public sealed record ImageUpload(string FileName, long Length, Func<Stream> OpenReadStream);
