using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin.GetRecycleBins;

/// <summary>The bin names accepted by the other recycle bin requests.</summary>
public sealed record GetRecycleBinsQuery : IRequest<IReadOnlyCollection<string>>;

internal sealed class GetRecycleBinsQueryHandler : IRequestHandler<GetRecycleBinsQuery, IReadOnlyCollection<string>>
{
    public Task<IReadOnlyCollection<string>> Handle(GetRecycleBinsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(RecycleBinCatalog.Names);
}
