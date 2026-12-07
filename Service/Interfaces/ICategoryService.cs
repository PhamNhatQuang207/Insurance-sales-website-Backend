using BIC_be.Dtos;
using MyInsuranceApi.Models;

namespace BIC_be.Service.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllCategoriesAsync(CancellationToken ct = default);
    Task<Category?> GetCategoryByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ProductSlugDto>> GetProductsByCategoryAsync(int categoryId, CancellationToken ct = default);
    Task<IReadOnlyList<CategoryHeaderDto>> GetCategoriesByParentIdAsync(int parentId, CancellationToken ct = default);
}
