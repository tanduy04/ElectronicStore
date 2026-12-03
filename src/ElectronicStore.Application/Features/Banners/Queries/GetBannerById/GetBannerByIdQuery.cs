using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Banners.Queries.GetBannerById;

public sealed record GetBannerByIdQuery(int BannerId) : IRequest<Result<BannerResponse>>;
