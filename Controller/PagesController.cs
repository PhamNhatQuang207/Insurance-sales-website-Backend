using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BIC_be.Dtos;
using System.Text.Json;
namespace MyInsuranceApi.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class PagesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
    private static List<StaticPageDto>? _staticPages;
    private static readonly object _lock = new object();

    public PagesController(IWebHostEnvironment env)
    {
        _env = env;
        LoadStaticPagesData();
    }

    private void LoadStaticPagesData()
    {
        if (_staticPages == null)
        {
            lock (_lock)
            {
                if (_staticPages == null)
                {
                    var filePath = Path.Combine(_env.ContentRootPath, "Data", "StaticPagesData.json");
                    if (System.IO.File.Exists(filePath))
                    {
                        var jsonString = System.IO.File.ReadAllText(filePath);
                        _staticPages = JsonSerializer.Deserialize<List<StaticPageDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    else
                    {
                        _staticPages = new List<StaticPageDto>();
                    }
                }
            }
        }
    }

    [HttpGet("{pageName}")]
    public IActionResult GetPageContent(string pageName)
    {
        var pageData = _staticPages?.FirstOrDefault(p => p.PageName?.ToLower() == pageName.ToLower());

        if (pageData == null)
        {
            return NotFound("Không tìm thấy trang này.");
        }

        return Ok(pageData);
    }
    }
}
