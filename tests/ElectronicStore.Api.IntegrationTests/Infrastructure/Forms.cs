using System.Net.Http.Headers;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

/// <summary>Builds multipart bodies the way the admin site sends them.</summary>
public static class Forms
{
    /// <summary>A real 1×1 PNG.</summary>
    public static readonly byte[] Png = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=");

    /// <summary>Text with an image extension, as a malicious upload would look.</summary>
    public static readonly byte[] FakePng = "<?php echo 'hi'; ?>"u8.ToArray();

    public static MultipartFormDataContent Multipart(params (string Name, string Value)[] fields)
    {
        var form = new MultipartFormDataContent();
        foreach (var (name, value) in fields)
            form.Add(new StringContent(value), name);

        return form;
    }

    public static MultipartFormDataContent WithFile(
        this MultipartFormDataContent form, string name, string fileName = "picture.png", byte[]? content = null)
    {
        var file = new ByteArrayContent(content ?? Png);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(file, name, fileName);

        return form;
    }
}
