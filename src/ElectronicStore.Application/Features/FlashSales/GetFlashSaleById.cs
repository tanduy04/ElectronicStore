using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.FlashSales;

public sealed record GetFlashSaleByIdQuery(int FlashSaleId) : IRequest<Result<FlashSaleResponse>>;

internal sealed class GetFlashSaleByIdQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetFlashSaleByIdQuery, Result<FlashSaleResponse>>
{
    public async Task<Result<FlashSaleResponse>> Handle(GetFlashSaleByIdQuery request, CancellationToken cancellationToken)
    {
        var flashSales = await db.FlashSales
            .Where(fs => fs.FlashSaleId == request.FlashSaleId)
            .ToResponsesAsync(images, cancellationToken);

        return flashSales.Count == 0 ? FlashSaleErrors.NotFound : flashSales[0];
    }
}
