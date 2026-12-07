using MyInsuranceApi.Models;

namespace BIC_be.Service.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken ct = default);
    Task<Product?> GetProductBySlugAsync(string slug, CancellationToken ct = default);
}
