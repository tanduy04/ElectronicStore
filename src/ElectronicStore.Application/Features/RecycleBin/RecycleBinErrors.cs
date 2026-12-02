using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.RecycleBin;

internal static class RecycleBinErrors
{
    public static readonly Error UnknownBin = Error.NotFound(
        "RecycleBin.UnknownBin",
        $"Unknown recycle bin. Use one of: {string.Join(", ", RecycleBinCatalog.Names)}.");

    public static readonly Error ParentDeleted = Error.Conflict(
        "RecycleBin.ParentDeleted",
        "This record belongs to a deleted record. Restore that one first.");

    public static Error RecordNotFound(int id) =>
        Error.NotFound("RecycleBin.RecordNotFound", $"No deleted record with id {id}.");
}
