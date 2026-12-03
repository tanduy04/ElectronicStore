using ElectronicStore.Application.Common;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Features.Orders;
using ElectronicStore.Application.Features.Orders.Commands.CancelOrder;
using ElectronicStore.Application.Features.Orders.Commands.RefundOrder;
using ElectronicStore.Application.Features.Orders.Commands.UpdateOrderStatus;
using ElectronicStore.Application.Features.Orders.Queries.GetMyOrders;
using ElectronicStore.Application.Features.Orders.Queries.GetOrderByCode;
using ElectronicStore.Application.Features.Orders.Queries.GetOrders;
using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class OrderController(ISender sender) : ApiController(sender)
{
    private const int DefaultOrderPageSize = 10;

    [HttpGet("getAll")]
    [Authorize(Roles = RoleNames.Staff)]
    public Task<IActionResult> GetAll(
        int pageNumber = 1, int pageSize = DefaultOrderPageSize, CancellationToken cancellationToken = default) =>
        FilterOrders(null, pageNumber, pageSize, cancellationToken);

    [HttpGet("filter")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> FilterOrders(
        string? status, int pageNumber = 1, int pageSize = DefaultOrderPageSize, CancellationToken cancellationToken = default)
    {
        var page = await Sender.Send(new GetOrdersQuery(status, pageNumber, pageSize), cancellationToken);
        return Ok(ToBody(page));
    }

    [HttpGet("getByOrderCode/{orderCode}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> GetByOrderCode(string orderCode, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetOrderByCodeQuery(orderCode), cancellationToken));

    [HttpGet("getByCustomer")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> GetByCustomer(CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetMyOrdersQuery(), cancellationToken));

    /// <summary>The body is the new status as a JSON string, e.g. <c>"Processing"</c>.</summary>
    [HttpPut("update-status/{orderCode}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> UpdateOrderStatus(
        string orderCode, [FromBody] string? newStatus, CancellationToken cancellationToken)
    {
        OrderStatus? status = EnumName.TryParse<OrderStatus>(newStatus, out var parsed) ? parsed : null;
        return FromResult(await Sender.Send(new UpdateOrderStatusCommand(orderCode, status), cancellationToken),
            () => new { Message = "Order status updated successfully", OrderCode = orderCode, NewStatus = newStatus });
    }

    [HttpPost("CancelOrder")]
    [Authorize]
    public async Task<IActionResult> CancelOrder(string orderCode, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new CancelOrderCommand(orderCode), cancellationToken),
            () => new { Message = "Order cancelled successfully", OrderCode = orderCode });

    [HttpPut("Refund")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> RefundOrder(string orderCode, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new RefundOrderCommand(orderCode), cancellationToken),
            () => new { Message = "Order refunded successfully", OrderCode = orderCode });

    private static object ToBody(PagedList<OrderResponse> page) => new
    {
        PageNumber = page.Page,
        PageSize = page.PageSize,
        TotalRecords = page.TotalCount,
        TotalPages = page.TotalPages,
        Data = page.Items
    };
}
