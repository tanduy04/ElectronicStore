namespace ElectronicStore.Application.Features.RecycleBin;

public sealed record DeletedRecordResponse(
    int Id,
    string? Name,
    DateTime? DeletedAt,
    int? DeletedBy,
    string? DeletedByUsername);
