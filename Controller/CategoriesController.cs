using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;
using BIC_be.Dtos;
namespace MyInsuranceApi.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            if (_context.Categories == null)
            {
                return NotFound("Không tìm thấy dữ liệu danh mục.");
            }
            return await _context.Categories.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategoryById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("ID không hợp lệ.");
            }

            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound($"Danh mục với ID '{id}' không tồn tại.");
            }

            return category;
        }
        [HttpGet("{id}/products")]
        public async Task<ActionResult<IEnumerable<ProductSlugDto>>> GetProductsByCategory(int id)
        {
            var products = await _context.Products
                                         .Where(p => p.G_Id == id)
                                         .Select(p => new ProductSlugDto
                                         {
                                             Id = p.Id,
                                             Title = p.Title,
                                             Slug = p.Slug
                                         })
                                         .ToListAsync();

            if (products == null || products.Count == 0)
            {
                return NotFound($"Không tìm thấy sản phẩm nào trong category có ID {id}.");
            }

            return products;
        }
        [HttpGet("with-product-headers")]
        public async Task<ActionResult<IEnumerable<CategoryHeaderDto>>> GetCategoriesWithProductHeaders()
        {
            var categories = await _context.Categories
                                 .Include(c => c.Products)
                                 .Select(c => new CategoryHeaderDto
                                 {
                                     Id = c.Id,
                                     Title = c.Title,
                                     Products = c.Products.Select(p => new ProductSlugDto
                                     {
                                         Id = p.Id,
                                         Title = p.Title,
                                         Slug = p.Slug
                                     }).ToList()
                                 })
                                 .ToListAsync();

            if (categories == null)
            {
                return NotFound();
            }

            return Ok(categories);
        }
    }
}
