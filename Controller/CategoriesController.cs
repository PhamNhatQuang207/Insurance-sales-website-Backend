using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using MyInsuranceApi.Models;

namespace BIC_be.Controller;

[Route("[controller]")]
[ApiController]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories(CancellationToken ct)
    {
        var categories = await categoryService.GetAllCategoriesAsync(ct);
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> GetCategoryById(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest("ID không hợp lệ.");
        }

        var category = await categoryService.GetCategoryByIdAsync(id, ct);
        if (category is null)
        {
            return NotFound($"Danh mục với ID '{id}' không tồn tại.");
        }

        return Ok(category);
    }

    [HttpGet("{id}/products")]
    public async Task<ActionResult<IEnumerable<ProductSlugDto>>> GetProductsByCategory(
        int id,
        CancellationToken ct)
    {
        var products = await categoryService.GetProductsByCategoryAsync(id, ct);
        if (products.Count == 0)
        {
            return NotFound($"Không tìm thấy sản phẩm nào trong category có ID {id}.");
        }

        return Ok(products);
    }

    [HttpGet("ca-nhan")]
    public async Task<ActionResult<IEnumerable<CategoryHeaderDto>>> GetPersonalCategories(CancellationToken ct)
    {
        var categories = await categoryService.GetCategoriesByParentIdAsync(0, ct);
        return Ok(categories);
    }

    [HttpGet("doanh-nghiep")]
    public async Task<ActionResult<IEnumerable<CategoryHeaderDto>>> GetBusinessCategories(CancellationToken ct)
    {
        var categories = await categoryService.GetCategoriesByParentIdAsync(1, ct);
        return Ok(categories);
    }
}
