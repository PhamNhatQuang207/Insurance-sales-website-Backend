using BIC_be.Dtos;
using BIC_be.Extensions;
using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyInsuranceApi.Models;

namespace BIC_be.Controller;

[Route("[controller]")]
[ApiController]
[Authorize]
public class CartController(ICartService cartService) : ControllerBase
{
    [HttpPost("create")]
    public async Task<IActionResult> CreateCart(
        [FromBody] CartCreateDto cartCreateDto,
        CancellationToken ct)
    {
        var requesterId = User.GetUserId();
        if (requesterId is null)
        {
            return Unauthorized();
        }

        var (cart, isCreated) = await cartService.GetOrCreateCartAsync(
            cartCreateDto.UserId,
            requesterId.Value,
            User.IsAdmin(),
            ct);

        return isCreated
            ? CreatedAtAction(nameof(GetCartByUserId), new { userId = cart.UserId }, cart)
            : Ok(cart);
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<Cart>> GetCartByUserId(int userId, CancellationToken ct)
    {
        var requesterId = User.GetUserId();
        if (requesterId is null)
        {
            return Unauthorized();
        }

        var cart = await cartService.GetCartByUserIdAsync(
            userId,
            requesterId.Value,
            User.IsAdmin(),
            ct);

        if (cart is null)
        {
            return NotFound("Cart not found.");
        }

        return Ok(cart);
    }

    [HttpPost("{cartId}/items")]
    public async Task<IActionResult> AddItemToCart(
        int cartId,
        [FromBody] CartItemDto cartItemDto,
        CancellationToken ct)
    {
        var requesterId = User.GetUserId();
        if (requesterId is null)
        {
            return Unauthorized();
        }

        var cartItem = await cartService.AddItemToCartAsync(
            cartId,
            cartItemDto,
            requesterId.Value,
            User.IsAdmin(),
            ct);

        return CreatedAtAction(nameof(GetCartItem), new { cartItemId = cartItem.CartItemId }, cartItem);
    }

    [HttpGet("items/{cartItemId}")]
    public async Task<ActionResult<CartItem>> GetCartItem(int cartItemId, CancellationToken ct)
    {
        var requesterId = User.GetUserId();
        if (requesterId is null)
        {
            return Unauthorized();
        }

        var cartItem = await cartService.GetCartItemAsync(
            cartItemId,
            requesterId.Value,
            User.IsAdmin(),
            ct);

        if (cartItem is null)
        {
            return NotFound("Cart item not found.");
        }

        return Ok(cartItem);
    }

    [HttpPut("items/{cartItemId}")]
    public async Task<IActionResult> UpdateCartItem(
        int cartItemId,
        [FromBody] CartItemDto cartItemDto,
        CancellationToken ct)
    {
        var requesterId = User.GetUserId();
        if (requesterId is null)
        {
            return Unauthorized();
        }

        var updatedItem = await cartService.UpdateCartItemAsync(
            cartItemId,
            cartItemDto,
            requesterId.Value,
            User.IsAdmin(),
            ct);

        if (updatedItem is null)
        {
            return NotFound("Cart item not found.");
        }

        return Ok(updatedItem);
    }

    [HttpDelete("items/{cartItemId}")]
    public async Task<IActionResult> RemoveItemFromCart(int cartItemId, CancellationToken ct)
    {
        var requesterId = User.GetUserId();
        if (requesterId is null)
        {
            return Unauthorized();
        }

        var removed = await cartService.RemoveItemFromCartAsync(
            cartItemId,
            requesterId.Value,
            User.IsAdmin(),
            ct);

        if (!removed)
        {
            return NotFound("Cart item not found.");
        }

        return NoContent();
    }

    [HttpPost("items/{cartItemId}/checkout")]
    public async Task<IActionResult> CheckoutCartItem(int cartItemId, CancellationToken ct)
    {
        var requesterId = User.GetUserId();
        if (requesterId is null)
        {
            return Unauthorized();
        }

        var order = await cartService.CheckoutCartItemAsync(
            cartItemId,
            requesterId.Value,
            User.IsAdmin(),
            ct);

        if (order is null)
        {
            return NotFound("Cart item not found.");
        }

        return Ok(new { Message = "Item checkout successful", Order = order });
    }
}
