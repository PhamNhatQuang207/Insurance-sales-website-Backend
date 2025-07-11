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

        [HttpGet("ca-nhan")]
        public async Task<ActionResult<IEnumerable<CategoryHeaderDto>>> GetPersonalCategories()
        {
            return await GetCategoriesByParentId(0);
        }

        [HttpGet("doanh-nghiep")]
        public async Task<ActionResult<IEnumerable<CategoryHeaderDto>>> GetBusinessCategories()
        {
            return await GetCategoriesByParentId(1);
        }

        private async Task<ActionResult<IEnumerable<CategoryHeaderDto>>> GetCategoriesByParentId(int parentId)
        {
            var products = await _context.Products
                                        .Include(p => p.Category) // Include the Category navigation property
                                         .Where(p => p.P_Id == parentId) // Use the PId column directly
                                         .ToListAsync();
            
            if (!products.Any())
            {
                return Ok(new List<CategoryHeaderDto>());
            }
            
            var groupedProducts = products.GroupBy(p => p.G_Id); // Group by GId

            var result = new List<CategoryHeaderDto>();

            foreach (var group in groupedProducts)
            {
                var firstProductInGroup = group.First();
                
                var categoryDto = new CategoryHeaderDto
                {
                    Id = firstProductInGroup.Category?.Id ?? 0, 
                    Title = firstProductInGroup.Category?.Title, 
                    Products = group.Select(p => new ProductSlugDto
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Slug = p.Slug
                    }).ToList()
                };

                result.Add(categoryDto);
            }

            return Ok(result);
        }
    }
}
