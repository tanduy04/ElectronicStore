using ElectronicStore.Application.Features.Carts.Commands.AddToCart;
using ElectronicStore.Application.Features.Carts.Commands.ClearCart;
using ElectronicStore.Application.Features.Carts.Commands.RemoveFromCart;
using ElectronicStore.Application.Features.Carts.Commands.UpdateCartItem;
using ElectronicStore.Application.Features.Carts.Queries.GetCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public sealed class CartController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        var cart = await Sender.Send(new GetCartQuery(), cancellationToken);
        return Success(cart, cart.Count == 0 ? "Your cart is empty." : null);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), "Product added to cart successfully.");

    [HttpPut("update")]
    public async Task<IActionResult> UpdateQuantity([FromBody] UpdateCartItemCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), "Product quantity updated successfully.");

    [HttpDelete("remove/{productId}")]
    public async Task<IActionResult> RemoveFromCart(int productId, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new RemoveFromCartCommand(productId), cancellationToken),
            "Product removed from cart successfully.");

    [HttpDelete("clear")]
    public async Task<IActionResult> ClearCart(CancellationToken cancellationToken)
    {
        await Sender.Send(new ClearCartCommand(), cancellationToken);
        return Success("All products removed from cart successfully.");
    }
}
