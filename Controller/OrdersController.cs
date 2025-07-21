using BIC_be.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;

namespace BIC_be.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] OrderCreateDto orderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var product = await _context.Products.FindAsync(orderDto.ProductId);
            if (product == null)
            {
                return NotFound($"Sản phẩm với ID {orderDto.ProductId} không tồn tại.");
            }
            var newOrder = new Order
            {
                ProductId = orderDto.ProductId,
                ProductName = product.Title ?? string.Empty,
                Price = product.Price ?? 0,


                BuyerName = orderDto.BuyerName,
                BuyerId = orderDto.BuyerId,
                BuyerEmail = orderDto.BuyerEmail,
                BuyerPhone = orderDto.BuyerPhone,
                BuyerAddress = orderDto.BuyerAddress,
                BuyerNote = orderDto.BuyerNote,
                ReceiverName = orderDto.ReceiverName,
                ReceiverAddress = orderDto.ReceiverAddress,
                ReceiverNote = orderDto.ReceiverNote,
                PaymentStatus = "Pending" // Trạng thái mặc định khi mới tạo
            };

            // 7. Lưu vào Database
            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();

            // 8. Trả về kết quả
            // CreatedAtAction là một response chuẩn, trả về 201 Created và URI của tài nguyên mới
            return CreatedAtAction(nameof(GetOrderById), new { id = newOrder.Id }, newOrder);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrderById(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return order;
        }

    }
}
