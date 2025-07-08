using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;
namespace BIC_be.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet("bySlug/{slug}")]
        public async Task<ActionResult<Product>> GetProductBySlug(string slug)
        {
            if (string.IsNullOrEmpty(slug))
            {
                return BadRequest("Slug không được rỗng.");
            }

            if (_context.Products == null)
            {
                return NotFound();
            }

            // Tìm sản phẩm bằng 'slug'
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Slug == slug);

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }

    }
}
