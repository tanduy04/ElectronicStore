using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin.Queries.GetRecycleBins;

/// <summary>The bin names accepted by the other recycle bin requests.</summary>
public sealed record GetRecycleBinsQuery : IRequest<IReadOnlyCollection<string>>;
