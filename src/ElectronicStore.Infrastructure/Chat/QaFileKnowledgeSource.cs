using ElectronicStore.Application.Abstractions.Chat;
using Microsoft.AspNetCore.Hosting;

namespace ElectronicStore.Infrastructure.Chat;

/// <summary>
/// Reads <c>wwwroot/qa.txt</c>: each pair is a line starting with <c>Q:</c> followed by one starting with <c>A:</c>.
/// </summary>
internal sealed class QaFileKnowledgeSource(IWebHostEnvironment environment) : IKnowledgeSource
{
    private const string FileName = "qa.txt";

    public async Task<IReadOnlyList<KnowledgeEntry>?> LoadAsync(CancellationToken cancellationToken)
    {
        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var path = Path.Combine(webRoot, FileName);
        if (!File.Exists(path))
            return null;

        return Parse(await File.ReadAllLinesAsync(path, cancellationToken));
    }

    internal static IReadOnlyList<KnowledgeEntry> Parse(IEnumerable<string> lines)
    {
        var entries = new List<KnowledgeEntry>();
        string? question = null;

        foreach (var line in lines.Select(l => l.Trim()))
        {
            if (line.StartsWith("Q:", StringComparison.OrdinalIgnoreCase))
            {
                question = line[2..].Trim();
            }
            else if (line.StartsWith("A:", StringComparison.OrdinalIgnoreCase) && question is not null)
            {
                entries.Add(new KnowledgeEntry(question, line[2..].Trim()));
                question = null;
            }
        }

        return entries;
    }
}
