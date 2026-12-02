using ElectronicStore.Application.Abstractions.Storage;
using FluentValidation;

namespace ElectronicStore.Application.Common.Images;

/// <summary>Accepts real JPEG, PNG, GIF and WebP files up to <see cref="MaxBytes"/>.</summary>
public static class ImageUploadRules
{
    public const long MaxBytes = 10 * 1024 * 1024;

    public const string InvalidImageMessage = "Please upload a valid image file (jpg, jpeg, png, gif, webp).";

    public const string SizeMessage = "The image must be between 1 byte and 10 MB.";

    private const int HeaderLength = 12;

    private static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

    /// <summary>RIFF is a container: it is a WebP image only when bytes 8–11 read "WEBP".</summary>
    private static readonly byte[] Riff = "RIFF"u8.ToArray();

    /// <summary>File signatures; a renamed text or script file has none of them.</summary>
    private static readonly byte[][] Signatures =
    [
        [0xFF, 0xD8, 0xFF], // JPEG
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], // PNG
        "GIF8"u8.ToArray(),
        Riff
    ];

    /// <summary>Checks an optional image; add <c>NotNull()</c> where one is required.</summary>
    public static IRuleBuilderOptionsConditions<T, ImageUpload?> ValidImage<T>(this IRuleBuilder<T, ImageUpload?> rule) =>
        rule.Custom((image, context) =>
        {
            if (image is not null && Check(image) is { } error)
                context.AddFailure(error);
        });

    /// <summary>Why the upload is not an acceptable image, or null when it is.</summary>
    public static string? Check(ImageUpload image)
    {
        if (!HasImageExtension(image))
            return InvalidImageMessage;

        if (image.Length is < 1 or > MaxBytes)
            return SizeMessage;

        return HasImageSignature(image) ? null : InvalidImageMessage;
    }

    private static bool HasImageExtension(ImageUpload image) =>
        Extensions.Contains(Path.GetExtension(image.FileName).ToLowerInvariant());

    private static bool HasImageSignature(ImageUpload image)
    {
        var header = new byte[HeaderLength];
        using var stream = image.OpenReadStream();
        var read = stream.ReadAtLeast(header, HeaderLength, throwOnEndOfStream: false);
        var signature = Signatures.FirstOrDefault(s => header.AsSpan(0, read).StartsWith(s));
        if (signature is null)
            return false;

        return signature != Riff || read == HeaderLength && header.AsSpan(8).SequenceEqual("WEBP"u8);
    }
}
