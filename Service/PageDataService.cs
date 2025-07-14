using System;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Primitives;
using System.IO;
namespace BIC_be.Service;

public class PageDataService
{
    private readonly IMemoryCache _cache;
    private readonly IWebHostEnvironment _env;
    private const string CacheKey = "PageDataContent";

    public PageDataService(IMemoryCache cache, IWebHostEnvironment env)
    {
        _cache = cache;
        _env = env;
    }

    public async Task<string> GetPageContentAsync()
    {
        // Thử lấy dữ liệu từ cache
        if (_cache.TryGetValue(CacheKey, out string? pageContent) && pageContent != null)
        {
            return pageContent;
        }

        // Đường dẫn đến tệp JSON
        var filePath = Path.Combine(_env.ContentRootPath, "Data", "StaticPagesData.json");
        pageContent = await File.ReadAllTextAsync(filePath);

        // Cấu hình cache với sự phụ thuộc vào tệp
        var cacheEntryOptions = new MemoryCacheEntryOptions();

        // Tạo IChangeToken để theo dõi sự thay đổi của tệp
        IChangeToken changeToken = new PhysicalFileProvider(Path.Combine(_env.ContentRootPath, "Data"))
            .Watch("StaticPagesData.json");

        // Đặt token vào tùy chọn của cache
        cacheEntryOptions.AddExpirationToken(changeToken);

        // Lưu dữ liệu vào cache
        _cache.Set(CacheKey, pageContent, cacheEntryOptions);

        return pageContent;
    }
}
