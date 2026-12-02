using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin;

public sealed record RestoreDeletedRecordCommand(string Bin, int Id) : IRequest<Result>;

internal sealed class RestoreDeletedRecordCommandHandler(IAppDbContext db)
    : IRequestHandler<RestoreDeletedRecordCommand, Result>
{
    public async Task<Result> Handle(RestoreDeletedRecordCommand request, CancellationToken cancellationToken)
    {
        if (!RecycleBinCatalog.TryGet(request.Bin, out var bin))
            return RecycleBinErrors.UnknownBin;

        return await bin.RestoreAsync(db, request.Id, cancellationToken);
    }
}
