using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Brands.Queries.GetBrandById;

public sealed record GetBrandByIdQuery(int BrandId) : IRequest<Result<BrandResponse>>;
