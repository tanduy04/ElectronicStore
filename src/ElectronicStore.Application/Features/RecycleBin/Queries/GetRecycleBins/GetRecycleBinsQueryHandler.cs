using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin.Queries.GetRecycleBins;

internal sealed class GetRecycleBinsQueryHandler : IRequestHandler<GetRecycleBinsQuery, IReadOnlyCollection<string>>
{
    public Task<IReadOnlyCollection<string>> Handle(GetRecycleBinsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(RecycleBinCatalog.Names);
}
