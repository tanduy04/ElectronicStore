using MediatR;

namespace ElectronicStore.Application.Features.Banners.Queries.GetBanners;

public sealed record GetBannersQuery : IRequest<IReadOnlyList<BannerResponse>>;
