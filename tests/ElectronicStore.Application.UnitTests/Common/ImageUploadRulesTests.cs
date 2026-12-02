using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using FluentValidation;

namespace ElectronicStore.Application.UnitTests.Common;

public class ImageUploadRulesTests
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0x0D];
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0, 0x10, 0x4A, 0x46, 0x49, 0x46, 0, 1];
    private static readonly byte[] Gif = "GIF89a\u0001\0\u0001\0\0\0"u8.ToArray();
    private static readonly byte[] WebP = "RIFF$\0\0\0WEBPVP8 "u8.ToArray();
    private static readonly byte[] Wave = "RIFF$\0\0\0WAVEfmt "u8.ToArray();
    private static readonly byte[] Script = "<script>alert(1)</script>"u8.ToArray();

    public static TheoryData<string, byte[]> RealImages => new()
    {
        { "photo.png", Png },
        { "photo.JPG", Jpeg },
        { "photo.jpeg", Jpeg },
        { "photo.gif", Gif },
        { "photo.webp", WebP }
    };

    public static TheoryData<string, byte[]> FakeImages => new()
    {
        { "photo.png", Script },
        { "photo.webp", Wave },
        { "photo.exe", Png },
        { "photo", Png },
        { "photo.png", [0x89, 0x50] }
    };

    [Theory]
    [MemberData(nameof(RealImages))]
    public void Real_images_are_accepted(string fileName, byte[] content) =>
        Assert.Null(ImageUploadRules.Check(Upload(fileName, content)));

    [Theory]
    [MemberData(nameof(FakeImages))]
    public void Wrong_extension_or_content_is_rejected(string fileName, byte[] content) =>
        Assert.Equal(ImageUploadRules.InvalidImageMessage, ImageUploadRules.Check(Upload(fileName, content)));

    [Theory]
    [InlineData(0)]
    [InlineData(ImageUploadRules.MaxBytes + 1)]
    public void Empty_or_oversized_files_are_rejected(long length) =>
        Assert.Equal(ImageUploadRules.SizeMessage, ImageUploadRules.Check(Upload("photo.png", Png) with { Length = length }));

    [Fact]
    public void The_rule_reports_on_the_image_property_and_allows_no_image()
    {
        var validator = new InlineValidator<Form>();
        validator.RuleFor(f => f.Image).ValidImage();

        var invalid = validator.Validate(new Form(Upload("photo.png", Script)));

        Assert.Equal(nameof(Form.Image), Assert.Single(invalid.Errors).PropertyName);
        Assert.True(validator.Validate(new Form(null)).IsValid);
    }

    private static ImageUpload Upload(string fileName, byte[] content) =>
        new(fileName, content.Length, () => new MemoryStream(content));

    private sealed record Form(ImageUpload? Image);
}
