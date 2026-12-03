using ElectronicStore.Application.Features.FlashSales.Commands.UpdateFlashSale;
using ElectronicStore.Application.Features.FlashSales.Commands.UpdateFlashSaleItem;

namespace ElectronicStore.Api.Dto;

/// <summary>JSON body for rescheduling a flash sale; validated by the use case.</summary>
public sealed class FlashSaleEditDto
{
    public string? FlashSaleName { get; set; }

    public string? Description { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public UpdateFlashSaleCommand ToCommand(int flashSaleId) =>
        new(flashSaleId, FlashSaleName, Description, Date, StartTime, EndTime);
}

/// <summary>JSON body for changing the sale price and units of an item.</summary>
public sealed class FlashSaleItemDto
{
    public decimal SellPrice { get; set; }

    public int Quantity { get; set; }

    public UpdateFlashSaleItemCommand ToCommand(int itemId) => new(itemId, SellPrice, Quantity);
}
