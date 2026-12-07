using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using MyInsuranceApi.Models;

namespace BIC_be.Controller;

[Route("[controller]")]
[ApiController]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet("{slug}")]
    public async Task<ActionResult<Product>> GetProductBySlug(string slug, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return BadRequest("Slug không được rỗng.");
        }

        var product = await productService.GetProductBySlugAsync(slug, ct);
        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts(CancellationToken ct)
    {
        var products = await productService.GetAllProductsAsync(ct);
        return Ok(products);
    }
}
