using ElectronicStore.Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Imports;

internal static class ImportCodes
{
    private const string DateFormat = "ddMMyyyy";
    private const int FirstNumber = 1001;

    /// <summary>The day (ddMMyyyy) followed by a running number that starts at 1001 every day.</summary>
    public static async Task<string> NextAsync(this IAppDbContext db, DateTime localNow, CancellationToken cancellationToken)
    {
        var prefix = localNow.ToString(DateFormat);
        var lastCode = await db.Imports
            .Where(i => i.ImportCode.StartsWith(prefix))
            .OrderByDescending(i => i.ImportCode)
            .Select(i => i.ImportCode)
            .FirstOrDefaultAsync(cancellationToken);

        var next = lastCode is not null && int.TryParse(lastCode[prefix.Length..], out var last) ? last + 1 : FirstNumber;
        return $"{prefix}{next}";
    }
}
