using BIC_be.Dtos;
using MyInsuranceApi.Models;

namespace BIC_be.Service.Interfaces;

public interface ICartService
{
    Task<(Cart Cart, bool IsCreated)> GetOrCreateCartAsync(int targetUserId, int requesterUserId, bool isAdmin, CancellationToken ct = default);
    Task<Cart?> GetCartByUserIdAsync(int targetUserId, int requesterUserId, bool isAdmin, CancellationToken ct = default);
    Task<CartItem> AddItemToCartAsync(int cartId, CartItemDto dto, int requesterUserId, bool isAdmin, CancellationToken ct = default);
    Task<CartItem?> GetCartItemAsync(int cartItemId, int requesterUserId, bool isAdmin, CancellationToken ct = default);
    Task<CartItem?> UpdateCartItemAsync(int cartItemId, CartItemDto dto, int requesterUserId, bool isAdmin, CancellationToken ct = default);
    Task<bool> RemoveItemFromCartAsync(int cartItemId, int requesterUserId, bool isAdmin, CancellationToken ct = default);
    Task<Order?> CheckoutCartItemAsync(int cartItemId, int requesterUserId, bool isAdmin, CancellationToken ct = default);
}
