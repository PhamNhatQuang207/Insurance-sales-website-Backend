using BIC_be.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;

namespace BIC_be.Service;

public class ProductService(ApplicationDbContext context) : IProductService
{
    public async Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken ct = default)
    {
        return await context.Products
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<Product?> GetProductBySlugAsync(string slug, CancellationToken ct = default)
    {
        return await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug, ct);
    }
}
