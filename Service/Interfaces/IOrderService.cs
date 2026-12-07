using BIC_be.Dtos;
using MyInsuranceApi.Models;

namespace BIC_be.Service.Interfaces;

public interface IOrderService
{
    Task<Order?> CreateOrderAsync(OrderCreateDto orderDto, CancellationToken ct = default);
    Order AddOrderFromCartItem(CartItem cartItem);
    Task<Order?> GetOrderByIdAsync(int id, CancellationToken ct = default);
}
