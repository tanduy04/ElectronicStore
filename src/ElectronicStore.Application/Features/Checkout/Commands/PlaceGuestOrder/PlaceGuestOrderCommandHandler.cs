using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Payments;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Checkout.Commands.PlaceGuestOrder;

internal sealed class PlaceGuestOrderCommandHandler(
    IAppDbContext db,
    IPaymentGateway gateway,
    TimeProvider clock)
    : IRequestHandler<PlaceGuestOrderCommand, Result<GuestCheckoutResponse>>
{
    public async Task<Result<GuestCheckoutResponse>> Handle(
        PlaceGuestOrderCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetLocalNow().DateTime;
        var method = request.Method == PlaceGuestOrderCommand.VnPay ? PaymentMethod.VNPay : PaymentMethod.COD;
        var customer = await FindOrRecordBuyerAsync(request, cancellationToken);

        var placed = await db.PlaceOrderAsync(
            new OrderDraft(customer, request.ToRecipient(), method, request.Products!, request.VoucherCode, UsePoints: false),
            now,
            cancellationToken);

        if (placed.IsFailure)
            return placed.Error;

        await db.SaveChangesAsync(cancellationToken);
        var order = placed.Value;

        if (method == PaymentMethod.VNPay)
        {
            var url = gateway.CreatePaymentUrl(order.OrderCode, order.TotalAmount, request.ClientIp ?? "127.0.0.1", now);
            return new GuestCheckoutResponse(null, url);
        }

        return new GuestCheckoutResponse(order.ToPlacedResponse(), null);
    }

    private async Task<Customer> FindOrRecordBuyerAsync(PlaceGuestOrderCommand request, CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Phone == request.PhoneNumber, cancellationToken);

        if (customer is not null)
            return customer;

        customer = Customer.CreateGuest(request.FullName, request.PhoneNumber!, request.Address);
        db.Customers.Add(customer);
        return customer;
    }
}
