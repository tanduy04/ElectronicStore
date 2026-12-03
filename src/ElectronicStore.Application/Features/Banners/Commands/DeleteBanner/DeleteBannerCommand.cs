using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Banners.Commands.DeleteBanner;

/// <summary>Soft delete; the picture is kept so the banner can be restored.</summary>
public sealed record DeleteBannerCommand(int BannerId) : IRequest<Result>;
