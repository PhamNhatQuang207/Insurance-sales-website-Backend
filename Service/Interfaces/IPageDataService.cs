using BIC_be.Dtos;

namespace BIC_be.Service.Interfaces;

public interface IPageDataService
{
    Task<IReadOnlyList<StaticPageDto>> GetAllPagesAsync(CancellationToken ct = default);
    Task<StaticPageDto?> GetPageByNameAsync(string pageName, CancellationToken ct = default);
    Task<StaticPageDto?> UpdatePageAsync(string pageName, StaticPageDto updatedPage, CancellationToken ct = default);
}
