using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;

namespace BIC_be.Service;

public class CategoryService(ApplicationDbContext context) : ICategoryService
{
    public async Task<IReadOnlyList<Category>> GetAllCategoriesAsync(CancellationToken ct = default)
    {
        return await context.Categories
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<Category?> GetCategoryByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<IReadOnlyList<ProductSlugDto>> GetProductsByCategoryAsync(
        int categoryId,
        CancellationToken ct = default)
    {
        return await context.Products
            .AsNoTracking()
            .Where(p => p.G_Id == categoryId)
            .Select(p => new ProductSlugDto
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<CategoryHeaderDto>> GetCategoriesByParentIdAsync(
        int parentId,
        CancellationToken ct = default)
    {
        var products = await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.P_Id == parentId)
            .ToListAsync(ct);

        if (products.Count == 0)
        {
            return Array.Empty<CategoryHeaderDto>();
        }

        return products
            .GroupBy(p => p.G_Id)
            .Select(group =>
            {
                var firstProduct = group.First();
                return new CategoryHeaderDto
                {
                    Id = firstProduct.Category?.Id ?? 0,
                    Title = firstProduct.Category?.Title,
                    Products = group.Select(p => new ProductSlugDto
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Slug = p.Slug
                    }).ToList()
                };
            })
            .ToList();
    }
}
