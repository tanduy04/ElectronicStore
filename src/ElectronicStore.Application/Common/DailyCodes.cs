using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Common;

/// <summary>Codes made of the day (ddMMyyyy) and a running number that starts at 1001 every day.</summary>
internal static class DailyCodes
{
    private const string DateFormat = "ddMMyyyy";
    private const int FirstNumber = 1001;

    /// <summary>The code after the highest one of the same day in <paramref name="existingCodes"/>.</summary>
    public static async Task<string> NextAsync(
        IQueryable<string> existingCodes, DateTime localNow, CancellationToken cancellationToken)
    {
        var prefix = localNow.ToString(DateFormat);
        var lastCode = await existingCodes
            .Where(code => code.StartsWith(prefix))
            .OrderByDescending(code => code)
            .FirstOrDefaultAsync(cancellationToken);

        var next = lastCode is not null && int.TryParse(lastCode[prefix.Length..], out var last) ? last + 1 : FirstNumber;
        return $"{prefix}{next}";
    }
}
