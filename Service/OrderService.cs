using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;

namespace BIC_be.Service;

public class OrderService(
    ApplicationDbContext context,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<Order?> CreateOrderAsync(OrderCreateDto orderDto, CancellationToken ct = default)
    {
        var product = await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == orderDto.ProductId, ct);

        if (product is null)
        {
            return null;
        }

        var newOrder = new Order
        {
            ProductId = orderDto.ProductId,
            ProductName = TruncateProductName(product.Title ?? orderDto.ProductName),
            Price = orderDto.Price,
            BuyerName = orderDto.BuyerName,
            BuyerId = orderDto.BuyerId,
            BuyerEmail = orderDto.BuyerEmail,
            BuyerPhone = orderDto.BuyerPhone,
            BuyerAddress = orderDto.BuyerAddress,
            BuyerNote = orderDto.BuyerNote,
            ReceiverName = orderDto.ReceiverName,
            ReceiverAddress = orderDto.ReceiverAddress,
            ReceiverNote = orderDto.ReceiverNote,
            PaymentStatus = "Pending",
            TimeCreate = DateTime.UtcNow
        };

        context.Orders.Add(newOrder);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Created order {OrderId} for product {ProductId}", newOrder.Id, newOrder.ProductId);
        return newOrder;
    }

    public Order AddOrderFromCartItem(CartItem cartItem)
    {
        var order = new Order
        {
            ProductId = cartItem.ProductId,
            ProductName = TruncateProductName(cartItem.ProductName),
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

        context.Orders.Add(order);
        return order;
    }

    public async Task<Order?> GetOrderByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    private static string TruncateProductName(string? name)
    {
        var safeName = name ?? string.Empty;
        return safeName.Length > 50 ? safeName[..50] : safeName;
    }
}
