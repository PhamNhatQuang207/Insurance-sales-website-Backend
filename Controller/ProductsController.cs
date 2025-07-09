using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;
namespace MyInsuranceApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet("{slug}")]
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
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            if (_context.Products == null)
            {
                return NotFound("Không tìm thấy dữ liệu sản phẩm.");
            }
            return await _context.Products.ToListAsync();
        }
    }
}
