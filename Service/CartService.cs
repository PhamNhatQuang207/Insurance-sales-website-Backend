using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;

namespace BIC_be.Service;

public class CartService(
    ApplicationDbContext context,
    IOrderService orderService,
    ILogger<CartService> logger) : ICartService
{
    public async Task<(Cart Cart, bool IsCreated)> GetOrCreateCartAsync(
        int targetUserId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        EnsureOwnership(targetUserId, requesterUserId, isAdmin);

        var existingCart = await context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == targetUserId, ct);

        if (existingCart is not null)
        {
            return (existingCart, false);
        }

        var now = DateTime.UtcNow;
        var cart = new Cart
        {
            UserId = targetUserId,
            CreatedAt = now,
            LastModifiedAt = now
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync(ct);

        return (cart, true);
    }

    public async Task<Cart?> GetCartByUserIdAsync(
        int targetUserId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        EnsureOwnership(targetUserId, requesterUserId, isAdmin);

        return await context.Carts
            .AsNoTracking()
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == targetUserId, ct);
    }

    public async Task<CartItem> AddItemToCartAsync(
        int cartId,
        CartItemDto dto,
        int requesterUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var cart = await context.Carts.FindAsync([cartId], ct)
            ?? throw new KeyNotFoundException("Cart not found.");

        EnsureOwnership(cart.UserId, requesterUserId, isAdmin);

        var product = await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId, ct)
            ?? throw new KeyNotFoundException($"Product with ID {dto.ProductId} not found.");

        var now = DateTime.UtcNow;
        var cartItem = new CartItem
        {
            CartId = cartId,
            ProductId = dto.ProductId,
            ProductName = TruncateProductName(product.Title ?? dto.ProductName),
            Price = dto.Price,
            BuyerName = dto.BuyerName,
            BuyerId = dto.BuyerId,
            BuyerEmail = dto.BuyerEmail,
            BuyerPhone = dto.BuyerPhone,
            BuyerAddress = dto.BuyerAddress,
            BuyerNote = dto.BuyerNote,
            ReceiverName = dto.ReceiverName,
            ReceiverAddress = dto.ReceiverAddress,
            ReceiverNote = dto.ReceiverNote,
            PaymentStatus = "Pending",
            TimeCreate = now
        };

        context.CartItems.Add(cartItem);
        cart.LastModifiedAt = now;

        await context.SaveChangesAsync(ct);
        return cartItem;
    }

    public async Task<CartItem?> GetCartItemAsync(
        int cartItemId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var cartItem = await context.CartItems
            .AsNoTracking()
            .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId, ct);

        if (cartItem is null)
        {
            return null;
        }

        var cart = await context.Carts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CartId == cartItem.CartId, ct);

        if (cart is not null)
        {
            EnsureOwnership(cart.UserId, requesterUserId, isAdmin);
        }

        return cartItem;
    }

    public async Task<CartItem?> UpdateCartItemAsync(
        int cartItemId,
        CartItemDto dto,
        int requesterUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var cartItem = await context.CartItems.FindAsync([cartItemId], ct);
        if (cartItem is null)
        {
            return null;
        }

        var cart = await context.Carts.FindAsync([cartItem.CartId], ct);
        if (cart is not null)
        {
            EnsureOwnership(cart.UserId, requesterUserId, isAdmin);
            cart.LastModifiedAt = DateTime.UtcNow;
        }

        cartItem.BuyerName = dto.BuyerName;
        cartItem.BuyerId = dto.BuyerId;
        cartItem.BuyerEmail = dto.BuyerEmail;
        cartItem.BuyerPhone = dto.BuyerPhone;
        cartItem.BuyerAddress = dto.BuyerAddress;
        cartItem.BuyerNote = dto.BuyerNote;
        cartItem.ReceiverName = dto.ReceiverName;
        cartItem.ReceiverAddress = dto.ReceiverAddress;
        cartItem.ReceiverNote = dto.ReceiverNote;

        await context.SaveChangesAsync(ct);
        return cartItem;
    }

    public async Task<bool> RemoveItemFromCartAsync(
        int cartItemId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var cartItem = await context.CartItems.FindAsync([cartItemId], ct);
        if (cartItem is null)
        {
            return false;
        }

        var cart = await context.Carts.FindAsync([cartItem.CartId], ct);
        if (cart is not null)
        {
            EnsureOwnership(cart.UserId, requesterUserId, isAdmin);
            cart.LastModifiedAt = DateTime.UtcNow;
        }

        context.CartItems.Remove(cartItem);
        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<Order?> CheckoutCartItemAsync(
        int cartItemId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var cartItem = await context.CartItems.FindAsync([cartItemId], ct);
        if (cartItem is null)
        {
            return null;
        }

        var cart = await context.Carts.FindAsync([cartItem.CartId], ct);
        if (cart is not null)
        {
            EnsureOwnership(cart.UserId, requesterUserId, isAdmin);
        }

        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        var order = orderService.AddOrderFromCartItem(cartItem);
        context.CartItems.Remove(cartItem);

        if (cart is not null)
        {
            cart.LastModifiedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        logger.LogInformation(
            "Checked out cart item {CartItemId} into order {OrderId} by user {UserId}",
            cartItemId,
            order.Id,
            requesterUserId);

        return order;
    }

    private static void EnsureOwnership(int ownerUserId, int requesterUserId, bool isAdmin)
    {
        if (!isAdmin && ownerUserId != requesterUserId)
        {
            throw new UnauthorizedAccessException(
                "Bạn không có quyền truy cập giỏ hàng của người dùng khác.");
        }
    }

    private static string TruncateProductName(string? name)
    {
        var safeName = name ?? string.Empty;
        return safeName.Length > 50 ? safeName[..50] : safeName;
    }
}
