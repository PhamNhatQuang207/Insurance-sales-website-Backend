using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;
using MyInsuranceApi.Models.Csv;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace MyInsuranceApi.Service
{
    public class DatabaseSeederService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DatabaseSeederService> _logger;

        public DatabaseSeederService(ApplicationDbContext context, ILogger<DatabaseSeederService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedDatabaseAsync()
        {
            try
            {
                _logger.LogInformation("Starting database seeding process...");

                // Ensure database exists and apply any pending migrations
                _logger.LogInformation("Ensuring database exists and applying migrations...");
                await _context.Database.EnsureCreatedAsync();
                await _context.Database.MigrateAsync();

                // Check if data already exists
                if (await _context.Categories.AnyAsync() || await _context.Products.AnyAsync() || await _context.Users.AnyAsync())
                {
                    _logger.LogInformation("Database already contains data. Skipping seeding.");
                    return;
                }

                _logger.LogInformation("Database is empty. Starting data seeding...");

                // Seed Categories first
                await SeedCategoriesAsync();

                // Seed Users  
                await SeedUsersAsync();

                // Seed Products (after categories)
                await SeedProductsAsync();

                await _context.SaveChangesAsync();
                _logger.LogInformation("Database seeding completed successfully!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during database seeding");
                // Don't throw to prevent app from crashing - just log the error
                _logger.LogWarning("Application will continue without seeded data");
            }
        }

        private async Task SeedCategoriesAsync()
        {
            var csvPath = Path.Combine(Directory.GetCurrentDirectory(), "Seed", "mybic_categories.csv");
            if (!File.Exists(csvPath))
            {
                _logger.LogWarning("Categories CSV file not found at: {Path}", csvPath);
                return;
            }

            try
            {
                using var reader = new StringReader(await File.ReadAllTextAsync(csvPath));
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null, // Ignore missing fields
                    BadDataFound = null, // Ignore bad data
                    TrimOptions = TrimOptions.Trim
                });

                var csvCategories = csv.GetRecords<CategoryCsv>().ToList();
                var categories = new List<Category>();

                foreach (var csvCategory in csvCategories)
                {
                    try
                    {
                        var category = new Category
                        {
                            Id = csvCategory.Id,
                            Title = csvCategory.Title,
                            Slug = IsNullOrEmpty(csvCategory.Slug) ? null : csvCategory.Slug,
                            ParentId = ParseIntOrDefault(csvCategory.ParentId, 0),
                            SortOrder = ParseIntOrNull(csvCategory.SortOrder),
                            CreatedBy = IsNullOrEmpty(csvCategory.CreatedBy) ? "0" : csvCategory.CreatedBy,
                            UpdatedBy = IsNullOrEmpty(csvCategory.UpdatedBy) ? "0" : csvCategory.UpdatedBy,
                            Status = ParseByteOrDefault(csvCategory.Status, 1),
                            Link = IsNullOrEmpty(csvCategory.Link) ? null : csvCategory.Link
                        };

                        // Handle datetime fields
                        category.CreatedAt = ParseDateTimeOrNull(csvCategory.CreatedAt);
                        category.UpdatedAt = ParseDateTimeOrNull(csvCategory.UpdatedAt);

                        categories.Add(category);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("Failed to parse category with ID {Id}: {Error}", csvCategory.Id, ex.Message);
                    }
                }

                _context.Categories.AddRange(categories);
                _logger.LogInformation("Seeded {Count} categories", categories.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading categories CSV file");
            }
        }

        private async Task SeedUsersAsync()
        {
            var csvPath = Path.Combine(Directory.GetCurrentDirectory(), "Seed", "mybic_user.csv");
            if (!File.Exists(csvPath))
            {
                _logger.LogWarning("Users CSV file not found at: {Path}", csvPath);
                return;
            }

            try
            {
                using var reader = new StringReader(await File.ReadAllTextAsync(csvPath));
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    BadDataFound = null,
                    TrimOptions = TrimOptions.Trim
                });

                var csvUsers = csv.GetRecords<UserCsv>().ToList();
                var users = new List<User>();

                foreach (var csvUser in csvUsers)
                {
                    try
                    {
                        var user = new User
                        {
                            Id = csvUser.Id,
                            Username = csvUser.Username ?? string.Empty,
                            PasswordHash = csvUser.PasswordHash ?? string.Empty,
                            Role = csvUser.Role ?? string.Empty,
                            Email = IsNullOrEmpty(csvUser.Email) ? null : csvUser.Email,
                            FullName = IsNullOrEmpty(csvUser.FullName) ? null : csvUser.FullName,
                            RefreshToken = IsNullOrEmpty(csvUser.RefreshToken) ? null : csvUser.RefreshToken
                        };

                        // Parse required CreatedAt
                        if (DateTime.TryParse(csvUser.CreatedAt, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime createdAt))
                        {
                            user.CreatedAt = createdAt;
                        }
                        else
                        {
                            user.CreatedAt = DateTime.UtcNow; // Fallback to current time
                        }

                        // Parse optional RefreshTokenExpiryTime
                        user.RefreshTokenExpiryTime = ParseDateTimeOrNull(csvUser.RefreshTokenExpiryTime);

                        users.Add(user);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("Failed to parse user with ID {Id}: {Error}", csvUser.Id, ex.Message);
                    }
                }

                _context.Users.AddRange(users);
                _logger.LogInformation("Seeded {Count} users", users.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading users CSV file");
            }
        }

        private async Task SeedProductsAsync()
        {
            var csvPath = Path.Combine(Directory.GetCurrentDirectory(), "Seed", "mybic_products.csv");
            if (!File.Exists(csvPath))
            {
                _logger.LogWarning("Products CSV file not found at: {Path}", csvPath);
                return;
            }

            try
            {
                using var reader = new StringReader(await File.ReadAllTextAsync(csvPath));
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    BadDataFound = null,
                    TrimOptions = TrimOptions.Trim
                });

                var csvProducts = csv.GetRecords<ProductCsv>().ToList();
                var products = new List<Product>();

                foreach (var csvProduct in csvProducts)
                {
                    try
                    {
                        var product = new Product
                        {
                            Id = csvProduct.Id,
                            Title = IsNullOrEmpty(csvProduct.Title) ? null : csvProduct.Title,
                            Slug = IsNullOrEmpty(csvProduct.Slug) ? null : csvProduct.Slug,
                            Description = IsNullOrEmpty(csvProduct.Description) ? null : csvProduct.Description,
                            Content = IsNullOrEmpty(csvProduct.Content) ? null : csvProduct.Content,
                            Picture = IsNullOrEmpty(csvProduct.Picture) ? null : csvProduct.Picture,
                            Sort_Order = ParseIntOrNull(csvProduct.SortOrder),
                            Created_By = IsNullOrEmpty(csvProduct.CreatedBy) ? null : csvProduct.CreatedBy,
                            Updated_By = IsNullOrEmpty(csvProduct.UpdatedBy) ? null : csvProduct.UpdatedBy,
                            Status = ParseByteOrDefault(csvProduct.Status, 1),
                            P_Id = ParseIntOrNull(csvProduct.PId),
                            Keywords = IsNullOrEmpty(csvProduct.Keywords) ? null : csvProduct.Keywords,
                            Focus = ParseByteOrNull(csvProduct.Focus),
                            Old_Price = ParseDecimalOrNull(csvProduct.OldPrice),
                            Price = ParseDecimalOrNull(csvProduct.Price),
                            Code = IsNullOrEmpty(csvProduct.Code) ? null : csvProduct.Code,
                            Related = IsNullOrEmpty(csvProduct.Related) ? null : csvProduct.Related,
                            G_Id = ParseIntOrNull(csvProduct.GId),
                            Type = ParseIntOrNull(csvProduct.Type),
                            Short_Title = IsNullOrEmpty(csvProduct.ShortTitle) ? null : csvProduct.ShortTitle,
                            Quyen_Loi = IsNullOrEmpty(csvProduct.QuyenLoi) ? null : csvProduct.QuyenLoi,
                            Bieu_Phi = IsNullOrEmpty(csvProduct.BieuPhi) ? null : csvProduct.BieuPhi,
                            Boi_Thuong = IsNullOrEmpty(csvProduct.BoiThuong) ? null : csvProduct.BoiThuong,
                            Preorder = ParseByteOrNull(csvProduct.Preorder),
                            Pay_Later = ParseByteOrNull(csvProduct.PayLater),
                            Renewed_Status = ParseByteOrNull(csvProduct.RenewedStatus),
                            Quytac_Bieumau = IsNullOrEmpty(csvProduct.QuytacBieumau) ? null : csvProduct.QuytacBieumau
                        };

                        // Handle datetime fields
                        product.Created_At = ParseDateTimeOrNull(csvProduct.CreatedAt);
                        product.Updated_At = ParseDateTimeOrNull(csvProduct.UpdatedAt);

                        products.Add(product);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("Failed to parse product with ID {Id}: {Error}", csvProduct.Id, ex.Message);
                    }
                }

                _context.Products.AddRange(products);
                _logger.LogInformation("Seeded {Count} products", products.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading products CSV file");
            }
        }

        // Helper methods for parsing CSV values
        private static bool IsNullOrEmpty(string? value)
        {
            return string.IsNullOrEmpty(value) || value == "NULL" || value.Trim().Length == 0;
        }

        private static int ParseIntOrDefault(string? value, int defaultValue)
        {
            if (IsNullOrEmpty(value)) return defaultValue;
            return int.TryParse(value, out int result) ? result : defaultValue;
        }

        private static int? ParseIntOrNull(string? value)
        {
            if (IsNullOrEmpty(value)) return null;
            return int.TryParse(value, out int result) ? result : null;
        }

        private static byte ParseByteOrDefault(string? value, byte defaultValue)
        {
            if (IsNullOrEmpty(value)) return defaultValue;
            if (value == "1") return 1;
            if (value == "0") return 0;
            return byte.TryParse(value, out byte result) ? result : defaultValue;
        }

        private static byte? ParseByteOrNull(string? value)
        {
            if (IsNullOrEmpty(value)) return null;
            if (value == "1") return 1;
            if (value == "0") return 0;
            return byte.TryParse(value, out byte result) ? result : null;
        }

        private static decimal? ParseDecimalOrNull(string? value)
        {
            if (IsNullOrEmpty(value)) return null;
            return decimal.TryParse(value, out decimal result) ? result : null;
        }

        private static DateTime? ParseDateTimeOrNull(string? value)
        {
            if (IsNullOrEmpty(value)) return null;
            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result) ? result : null;
        }
    }
}
