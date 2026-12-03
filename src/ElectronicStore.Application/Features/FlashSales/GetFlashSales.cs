using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales;

public sealed record GetFlashSalesQuery : IRequest<IReadOnlyList<FlashSaleResponse>>;

internal sealed class GetFlashSalesQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetFlashSalesQuery, IReadOnlyList<FlashSaleResponse>>
{
    public async Task<IReadOnlyList<FlashSaleResponse>> Handle(GetFlashSalesQuery request, CancellationToken cancellationToken) =>
        await db.FlashSales.ToResponsesAsync(images, cancellationToken);
}
