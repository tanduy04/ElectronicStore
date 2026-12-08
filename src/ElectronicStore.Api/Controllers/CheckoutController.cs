using ElectronicStore.Application.Features.Checkout;
using ElectronicStore.Application.Features.Checkout.Commands.ConfirmVnPayPayment;
using ElectronicStore.Application.Features.Checkout.Commands.CreateVnPayPayment;
using ElectronicStore.Application.Features.Checkout.Commands.PlaceCodOrder;
using ElectronicStore.Application.Features.Checkout.Commands.PlaceGuestOrder;
using ElectronicStore.Application.Features.Checkout.Queries.CheckVoucher;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class CheckoutController(ISender sender) : ApiController(sender)
{
    private const string OrderPlaced = "Order successful";

    [HttpGet("check-voucher/{voucherCode}")]
    [Authorize]
    public async Task<IActionResult> CheckVoucher(string voucherCode, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new CheckVoucherQuery(voucherCode), cancellationToken));

    [HttpPost("cod")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> CheckoutCod(PlaceCodOrderCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), PlacedBody);

    [HttpPost("CreateVnPayPayment")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> CreateVnPayPayment(
        CreateVnPayPaymentCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command with { ClientIp = ClientIp }, cancellationToken),
            url => new { PaymentUrl = url });

    [HttpPost("Payment-without-login")]
    public async Task<IActionResult> CheckoutAsGuest(PlaceGuestOrderCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command with { ClientIp = ClientIp }, cancellationToken),
            placed => placed.PaymentUrl is { } url ? new { PaymentUrl = url } : PlacedBody(placed.Order!));

    /// <summary>VNPay sends the buyer back here with the outcome in the query string.</summary>
    [HttpGet("VnPayReturn")]
    public async Task<IActionResult> VnPayReturn([FromQuery] Dictionary<string, string> query, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new ConfirmVnPayPaymentCommand(query), cancellationToken),
            order => new { Message = "Payment successful", Order = order });

    private string ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

    private static object PlacedBody(PlacedOrderResponse order) => new
    {
        order.OrderCode,
        order.Total,
        order.DiscountVoucher,
        order.DiscountPoint,
        Message = OrderPlaced
    };
}
