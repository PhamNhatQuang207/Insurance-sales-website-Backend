using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Primitives;
using BIC_be.Dtos;
using Microsoft.AspNetCore.Authorization;
namespace MyInsuranceApi.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class PagesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "StaticPagesData";
        public PagesController(IWebHostEnvironment env, IMemoryCache cache)
        {
            _env = env;
            _cache = cache;
        }

        private async Task<List<StaticPageDto>> GetStaticPagesDataAsync()
        {
            // Kiểm tra xem dữ liệu đã có trong cache chưa
            if (_cache.TryGetValue(CacheKey, out List<StaticPageDto>? staticPages))
            {
                return staticPages!;
            }

            // Đường dẫn đến tệp JSON
            var filePath = Path.Combine(_env.ContentRootPath, "Data", "StaticPagesData.json");

            if (System.IO.File.Exists(filePath))
            {
                var jsonString = await System.IO.File.ReadAllTextAsync(filePath);
                staticPages = JsonSerializer.Deserialize<List<StaticPageDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            else
            {
                staticPages = new List<StaticPageDto>();
            }

            // Cấu hình cache với sự phụ thuộc vào tệp
            var cacheEntryOptions = new MemoryCacheEntryOptions();
            IChangeToken changeToken = new PhysicalFileProvider(Path.Combine(_env.ContentRootPath, "Data"))
                .Watch("StaticPagesData.json");

            cacheEntryOptions.AddExpirationToken(changeToken);

            // Lưu dữ liệu vào cache
            _cache.Set(CacheKey, staticPages, cacheEntryOptions);

            return staticPages!;
        }

        [HttpGet("{pageName}")]
        public async Task<IActionResult> GetPageContent(string pageName)
        {
            var staticPages = await GetStaticPagesDataAsync();
            var pageData = staticPages.FirstOrDefault(p => p.PageName?.ToLower() == pageName.ToLower());

            if (pageData == null)
            {
                return NotFound("Không tìm thấy trang này.");
            }

            return Ok(pageData);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllPages()
        {
            var staticPages = await GetStaticPagesDataAsync();
            return Ok(staticPages);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("{pageName}")]
        public async Task<IActionResult> UpdatePage(string pageName, [FromBody] StaticPageDto newPage)
        {
            var staticPages = await GetStaticPagesDataAsync();
            var pageData = staticPages.FirstOrDefault(p => p.PageName?.ToLower() == pageName.ToLower());

            if (pageData == null)
            {
                return NotFound("Không tìm thấy trang này.");
            }

            // Cập nhật dữ liệu trang
            pageData.MainImage = newPage.MainImage;
            pageData.HeaderTitle = newPage.HeaderTitle;
            pageData.PageTitle = newPage.PageTitle;
            pageData.Sections = newPage.Sections;

            // Lưu dữ liệu vào file JSON
            var filePath = Path.Combine(_env.ContentRootPath, "Data", "StaticPagesData.json");
            
            try
            {
                // Tạo thư mục nếu chưa tồn tại
                var directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }

                // Serialize và ghi vào file
                var jsonString = JsonSerializer.Serialize(staticPages, new JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                
                await System.IO.File.WriteAllTextAsync(filePath, jsonString);

                // Xóa cache để buộc reload dữ liệu mới
                _cache.Remove(CacheKey);

                return Ok(pageData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lưu dữ liệu: {ex.Message}");
            }
        }
    }
}
