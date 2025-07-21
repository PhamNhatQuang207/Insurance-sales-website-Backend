using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyInsuranceApi.Models;
using BIC_be.Dtos;
using Microsoft.AspNetCore.Authorization;
using MyInsuranceApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BIC_be.Controller
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateCart([FromBody] CartCreateDto cartCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (cartCreateDto == null || cartCreateDto.UserId <= 0)
            {
                return BadRequest("Invalid cart data.");
            }

            // Check if user already has a cart
            var existingCart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == cartCreateDto.UserId);
            if (existingCart != null)
            {
                return Ok(new { Message = "Cart already exists", Cart = existingCart });
            }

            var cart = new Cart
            {
                UserId = cartCreateDto.UserId,
                CreatedAt = DateTime.UtcNow,
                LastModifiedAt = DateTime.UtcNow
            };

            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCartByUserId), new { userId = cart.UserId }, cart);
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<Cart>> GetCartByUserId(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);
            
            if (cart == null)
            {
                return NotFound("Cart not found.");
            }
            
            return Ok(cart);
        }

        [HttpPost("{cartId}/items")]
        public async Task<IActionResult> AddItemToCart(int cartId, [FromBody] CartItemDto cartItemDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cart = await _context.Carts.FindAsync(cartId);
            if (cart == null)
            {
                return NotFound("Cart not found.");
            }

            // Verify the product exists
            var product = await _context.Products.FindAsync(cartItemDto.ProductId);
            if (product == null)
            {
                return NotFound($"Product with ID {cartItemDto.ProductId} not found.");
            }

            var cartItem = new CartItem
            {
                CartId = cartId,
                ProductId = cartItemDto.ProductId,
                ProductName = product.Title ?? string.Empty,
                Price = product.Price ?? 0,
                BuyerName = cartItemDto.BuyerName,
                BuyerId = cartItemDto.BuyerId,
                BuyerEmail = cartItemDto.BuyerEmail,
                BuyerPhone = cartItemDto.BuyerPhone,
                BuyerAddress = cartItemDto.BuyerAddress,
                BuyerNote = cartItemDto.BuyerNote,
                ReceiverName = cartItemDto.ReceiverName,
                ReceiverAddress = cartItemDto.ReceiverAddress,
                ReceiverNote = cartItemDto.ReceiverNote,
                TimeCreate = DateTime.UtcNow
            };

            _context.CartItems.Add(cartItem);
            
            // Update cart last modified time
            cart.LastModifiedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCartItem), new { cartItemId = cartItem.CartItemId }, cartItem);
        }

        [HttpGet("items/{cartItemId}")]
        public async Task<ActionResult<CartItem>> GetCartItem(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
            {
                return NotFound("Cart item not found.");
            }
            
            return Ok(cartItem);
        }

        [HttpPut("items/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, [FromBody] CartItemDto cartItemDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
            {
                return NotFound("Cart item not found.");
            }

            // Update cart item properties
            cartItem.BuyerName = cartItemDto.BuyerName;
            cartItem.BuyerId = cartItemDto.BuyerId;
            cartItem.BuyerEmail = cartItemDto.BuyerEmail;
            cartItem.BuyerPhone = cartItemDto.BuyerPhone;
            cartItem.BuyerAddress = cartItemDto.BuyerAddress;
            cartItem.BuyerNote = cartItemDto.BuyerNote;
            cartItem.ReceiverName = cartItemDto.ReceiverName;
            cartItem.ReceiverAddress = cartItemDto.ReceiverAddress;
            cartItem.ReceiverNote = cartItemDto.ReceiverNote;

            // Update cart last modified time
            var cart = await _context.Carts.FindAsync(cartItem.CartId);
            if (cart != null)
            {
                cart.LastModifiedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(cartItem);
        }

        [HttpDelete("items/{cartItemId}")]
        public async Task<IActionResult> RemoveItemFromCart(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
            {
                return NotFound("Cart item not found.");
            }

            var cartId = cartItem.CartId;
            _context.CartItems.Remove(cartItem);

            // Update cart last modified time
            var cart = await _context.Carts.FindAsync(cartId);
            if (cart != null)
            {
                cart.LastModifiedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("{cartId}/items")]
        public async Task<ActionResult<IEnumerable<CartItem>>> GetCartItems(int cartId)
        {
            var cart = await _context.Carts.FindAsync(cartId);
            if (cart == null)
            {
                return NotFound("Cart not found.");
            }

            var cartItems = await _context.CartItems
                .Where(ci => ci.CartId == cartId)
                .ToListAsync();

            return Ok(cartItems);
        }

        [HttpPost("items/{cartItemId}/checkout")]
        public async Task<IActionResult> CheckoutCartItem(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
            {
                return NotFound("Cart item not found.");
            }

            // Create order from cart item
            var order = new Order
            {
                ProductId = cartItem.ProductId,
                ProductName = cartItem.ProductName,
                Price = cartItem.Price,
                BuyerName = cartItem.BuyerName,
                BuyerId = cartItem.BuyerId,
                BuyerEmail = cartItem.BuyerEmail,
                BuyerPhone = cartItem.BuyerPhone,
                BuyerAddress = cartItem.BuyerAddress,
                BuyerNote = cartItem.BuyerNote,
                ReceiverName = cartItem.ReceiverName,
                ReceiverAddress = cartItem.ReceiverAddress,
                ReceiverNote = cartItem.ReceiverNote,
                PaymentStatus = "Pending",
                TimeCreate = DateTime.UtcNow
            };

            _context.Orders.Add(order);

            // Remove the cart item after checkout
            _context.CartItems.Remove(cartItem);

            // Update cart last modified time
            var cart = await _context.Carts.FindAsync(cartItem.CartId);
            if (cart != null)
            {
                cart.LastModifiedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Item checkout successful", Order = order });
        }
    }
}
