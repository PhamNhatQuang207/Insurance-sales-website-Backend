using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using MyInsuranceApi.Models;

namespace BIC_be.Controller;

[Route("[controller]")]
[ApiController]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(
        [FromBody] OrderCreateDto orderDto,
        CancellationToken ct)
    {
        var newOrder = await orderService.CreateOrderAsync(orderDto, ct);
        if (newOrder is null)
        {
            return NotFound($"Sản phẩm với ID {orderDto.ProductId} không tồn tại.");
        }

        return CreatedAtAction(nameof(GetOrderById), new { id = newOrder.Id }, newOrder);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrderById(int id, CancellationToken ct)
    {
        var order = await orderService.GetOrderByIdAsync(id, ct);
        if (order is null)
        {
            return NotFound();
        }

        return Ok(order);
    }
}
