using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Enums;
using MediatR;

namespace ElectronicStore.Application.Features.Imports.Commands.ChangeImportStatus;

/// <summary>Finishes a pending import: delivered goods go into stock, a cancelled import changes nothing else.</summary>
public sealed record ChangeImportStatusCommand(int ImportId, ImportStatus? Status) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products];
}
