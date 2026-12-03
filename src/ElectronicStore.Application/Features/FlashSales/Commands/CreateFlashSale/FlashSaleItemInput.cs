namespace ElectronicStore.Application.Features.FlashSales.Commands.CreateFlashSale;

public sealed record FlashSaleItemInput(int ProductId, decimal SellPrice, int Quantity);
