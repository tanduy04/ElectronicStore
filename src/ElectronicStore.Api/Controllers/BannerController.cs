using ElectronicStore.Api.Common;
using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.Banners.Commands.CreateBanner;
using ElectronicStore.Application.Features.Banners.Commands.DeleteBanner;
using ElectronicStore.Application.Features.Banners.Commands.UpdateBanner;
using ElectronicStore.Application.Features.Banners.Queries.GetBannerById;
using ElectronicStore.Application.Features.Banners.Queries.GetBanners;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class BannerController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetBannersQuery(), cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetBannerByIdQuery(id), cancellationToken));

    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Create([FromForm] BannerDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(
            new CreateBannerCommand(dto.BannerName, dto.ImageFile.ToImageUpload()), cancellationToken));

    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Update(int id, [FromForm] BannerDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(
            new UpdateBannerCommand(id, dto.BannerName, dto.ImageFile.ToImageUpload()), cancellationToken));

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteBannerCommand(id), cancellationToken), "Banner deleted successfully.");
}
