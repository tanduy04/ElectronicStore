using MediatR;

namespace ElectronicStore.Application.Features.Maintenance.Commands.PurgeDeletedImages;

/// <summary>
/// Frees the disk of images of records soft deleted before <paramref name="DeletedBeforeUtc"/>. The records
/// stay (orders and history still point at them) and can still be restored, without their images.
/// Returns how many files were removed.
/// </summary>
public sealed record PurgeDeletedImagesCommand(DateTime DeletedBeforeUtc) : IRequest<int>;
