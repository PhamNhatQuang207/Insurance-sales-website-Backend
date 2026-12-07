using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BIC_be.Controller;

[Route("[controller]")]
[ApiController]
public class PagesController(IPageDataService pageDataService) : ControllerBase
{
    [HttpGet("{pageName}")]
    public async Task<IActionResult> GetPageContent(string pageName, CancellationToken ct)
    {
        var pageData = await pageDataService.GetPageByNameAsync(pageName, ct);
        if (pageData is null)
        {
            return NotFound("Không tìm thấy trang này.");
        }

        return Ok(pageData);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAllPages(CancellationToken ct)
    {
        var pages = await pageDataService.GetAllPagesAsync(ct);
        return Ok(pages);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{pageName}")]
    public async Task<IActionResult> UpdatePage(
        string pageName,
        [FromBody] StaticPageDto newPage,
        CancellationToken ct)
    {
        var updatedPage = await pageDataService.UpdatePageAsync(pageName, newPage, ct);
        if (updatedPage is null)
        {
            return NotFound("Không tìm thấy trang này.");
        }

        return Ok(updatedPage);
    }
}
