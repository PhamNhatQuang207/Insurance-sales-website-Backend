using System.Text.Json;
using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.FileProviders;

namespace BIC_be.Service;

public class PageDataService(
    IWebHostEnvironment env,
    IMemoryCache cache,
    ILogger<PageDataService> logger) : IPageDataService
{
    private const string CacheKey = "StaticPagesData";
    private const string DataFolderName = "Data";
    private const string DataFileName = "StaticPagesData.json";

    private static readonly SemaphoreSlim FileLock = new(1, 1);

    private static readonly JsonSerializerOptions ReadJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly JsonSerializerOptions WriteJsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task<IReadOnlyList<StaticPageDto>> GetAllPagesAsync(CancellationToken ct = default)
    {
        return await LoadPagesAsync(ct);
    }

    public async Task<StaticPageDto?> GetPageByNameAsync(string pageName, CancellationToken ct = default)
    {
        var pages = await LoadPagesAsync(ct);
        return pages.FirstOrDefault(p =>
            string.Equals(p.PageName, pageName, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<StaticPageDto?> UpdatePageAsync(
        string pageName,
        StaticPageDto updatedPage,
        CancellationToken ct = default)
    {
        await FileLock.WaitAsync(ct);
        try
        {
            var pages = await ReadPagesFromDiskAsync(ct);
            var existingPage = pages.FirstOrDefault(p =>
                string.Equals(p.PageName, pageName, StringComparison.OrdinalIgnoreCase));

            if (existingPage is null)
            {
                return null;
            }

            existingPage.MainImage = updatedPage.MainImage;
            existingPage.HeaderTitle = updatedPage.HeaderTitle;
            existingPage.PageTitle = updatedPage.PageTitle;
            existingPage.Sections = updatedPage.Sections;

            var filePath = GetDataFilePath();
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var jsonString = JsonSerializer.Serialize(pages, WriteJsonOptions);
            await File.WriteAllTextAsync(filePath, jsonString, ct);

            cache.Remove(CacheKey);
            logger.LogInformation("Updated static page {PageName}", pageName);
            return existingPage;
        }
        finally
        {
            FileLock.Release();
        }
    }

    private async Task<List<StaticPageDto>> LoadPagesAsync(CancellationToken ct)
    {
        if (cache.TryGetValue(CacheKey, out List<StaticPageDto>? cachedPages) && cachedPages is not null)
        {
            return cachedPages;
        }

        var pages = await ReadPagesFromDiskAsync(ct);
        var cacheEntryOptions = new MemoryCacheEntryOptions();
        var dataDirectory = Path.Combine(env.ContentRootPath, DataFolderName);

        if (Directory.Exists(dataDirectory))
        {
            var changeToken = new PhysicalFileProvider(dataDirectory).Watch(DataFileName);
            cacheEntryOptions.AddExpirationToken(changeToken);
        }

        cache.Set(CacheKey, pages, cacheEntryOptions);
        return pages;
    }

    private async Task<List<StaticPageDto>> ReadPagesFromDiskAsync(CancellationToken ct)
    {
        var filePath = GetDataFilePath();
        if (!File.Exists(filePath))
        {
            return new List<StaticPageDto>();
        }

        var jsonString = await File.ReadAllTextAsync(filePath, ct);
        return JsonSerializer.Deserialize<List<StaticPageDto>>(jsonString, ReadJsonOptions)
            ?? new List<StaticPageDto>();
    }

    private string GetDataFilePath() => Path.Combine(env.ContentRootPath, DataFolderName, DataFileName);
}
