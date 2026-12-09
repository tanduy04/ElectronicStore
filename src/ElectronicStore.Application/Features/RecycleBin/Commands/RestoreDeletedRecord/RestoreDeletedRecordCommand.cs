using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin.Commands.RestoreDeletedRecord;

public sealed record RestoreDeletedRecordCommand(string Bin, int Id) : IRequest<Result>, ICacheInvalidatingCommand
{
    // Any catalogue record can come back, so everything cached may be missing it.
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => CacheTags.All;
}
