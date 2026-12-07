using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;
using MyInsuranceApi.Models.Csv;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using BIC_be.Service.Interfaces;

namespace BIC_be.Service
{
    public class DatabaseSeederService : IDatabaseSeederService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DatabaseSeederService> _logger;

        public DatabaseSeederService(ApplicationDbContext context, ILogger<DatabaseSeederService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedDatabaseAsync(CancellationToken ct = default)
        {
            try
            {
                _logger.LogInformation("Starting database seeding process...");

                // Apply any pending migrations (do not call EnsureCreatedAsync before MigrateAsync)
                _logger.LogInformation("Applying pending database migrations...");
                await _context.Database.MigrateAsync(ct);

                // Check if data already exists
                if (await _context.Categories.AnyAsync(ct) || await _context.Products.AnyAsync(ct) || await _context.Users.AnyAsync(ct))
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
                            Link = IsNullOrEmpty(csvCategory.Link) ? null : csvCategory.Link,
                            Code = IsNullOrEmpty(csvCategory.Code) ? null : csvCategory.Code,
                            ShortTitle = IsNullOrEmpty(csvCategory.ShortTitle) ? null : csvCategory.ShortTitle,
                            Icon = IsNullOrEmpty(csvCategory.Icon) ? null : csvCategory.Icon,
                            Picture = IsNullOrEmpty(csvCategory.Picture) ? null : csvCategory.Picture,
                            PictureHover = IsNullOrEmpty(csvCategory.PictureHover) ? null : csvCategory.PictureHover,
                            AppIcon = IsNullOrEmpty(csvCategory.AppIcon) ? null : csvCategory.AppIcon,
                            Keyword = IsNullOrEmpty(csvCategory.Keyword) ? null : csvCategory.Keyword,
                            Description = IsNullOrEmpty(csvCategory.Description) ? null : csvCategory.Description,
                            ForWeb = ParseByteOrNull(csvCategory.ForWeb),
                            ForApp = ParseByteOrNull(csvCategory.ForApp),
                            ForAgent = ParseByteOrNull(csvCategory.ForAgent),
                            Type = ParseByteOrDefault(csvCategory.Type, 1), // Required field, default to 1
                            IsDeleted = ParseBoolOrDefault(csvCategory.IsDeleted, false)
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

                // Enable IDENTITY_INSERT for the table using transaction
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT mybic_category ON");
                    
                    // Insert categories one by one using raw SQL to ensure IDENTITY_INSERT works
                    foreach (var category in categories)
                    {
                        await _context.Database.ExecuteSqlRawAsync(@"
                            INSERT INTO mybic_category (id, title, slug, p_id, sort_order, created_at, created_by, updated_at, updated_by, status, link, code, short_title, icon, picture, picture_hover, app_icon, keyword, description, forweb, forapp, for_agent, type, is_deleted)
                            VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, {23})",
                            category.Id, category.Title, category.Slug, category.ParentId, category.SortOrder, 
                            category.CreatedAt, category.CreatedBy, category.UpdatedAt, category.UpdatedBy, 
                            category.Status, category.Link, category.Code, category.ShortTitle, category.Icon,
                            category.Picture, category.PictureHover, category.AppIcon, category.Keyword, 
                            category.Description, category.ForWeb, category.ForApp, category.ForAgent,
                            category.Type, category.IsDeleted);
                    }
                    
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT mybic_category OFF");
                    await transaction.CommitAsync();
                    
                    _logger.LogInformation("Seeded {Count} categories", categories.Count);
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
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

                // Enable IDENTITY_INSERT for the table using transaction
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT mybic_user ON");
                    
                    // Insert users one by one using raw SQL to ensure IDENTITY_INSERT works
                    foreach (var user in users)
                    {
                        await _context.Database.ExecuteSqlRawAsync(@"
                            INSERT INTO mybic_user (id, username, passwordHash, role, email, full_name, RefreshToken, created_at, RefreshTokenExpiryTime)
                            VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8})",
                            user.Id, user.Username, user.PasswordHash, user.Role, user.Email, 
                            user.FullName, user.RefreshToken, user.CreatedAt, user.RefreshTokenExpiryTime);
                    }
                    
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT mybic_user OFF");
                    await transaction.CommitAsync();
                    
                    _logger.LogInformation("Seeded {Count} users", users.Count);
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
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

                // Enable IDENTITY_INSERT for the table using transaction
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT mybic_products ON");
                    
                    // Insert products one by one using raw SQL to ensure IDENTITY_INSERT works
                    foreach (var product in products)
                    {
                        await _context.Database.ExecuteSqlRawAsync(@"
                            INSERT INTO mybic_products (id, title, slug, description, content, picture, sort_order, created_at, created_by, updated_at, updated_by, status, p_id, keywords, focus, old_price, price, code, related, g_id, type, short_title, quyen_loi, bieu_phi, boi_thuong, preorder, pay_later, renewed_status, quytac_bieumau)
                            VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}, {21}, {22}, {23}, {24}, {25}, {26}, {27}, {28})",
                            product.Id, product.Title, product.Slug, product.Description, product.Content, product.Picture,
                            product.Sort_Order, product.Created_At, product.Created_By, product.Updated_At, product.Updated_By,
                            product.Status, product.P_Id, product.Keywords, product.Focus, product.Old_Price, product.Price,
                            product.Code, product.Related, product.G_Id, product.Type, product.Short_Title, product.Quyen_Loi,
                            product.Bieu_Phi, product.Boi_Thuong, product.Preorder, product.Pay_Later, product.Renewed_Status,
                            product.Quytac_Bieumau);
                    }
                    
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT mybic_products OFF");
                    await transaction.CommitAsync();
                    
                    _logger.LogInformation("Seeded {Count} products", products.Count);
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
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

        private static bool ParseBoolOrDefault(string? value, bool defaultValue)
        {
            if (IsNullOrEmpty(value)) return defaultValue;
            if (value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
            if (value == "0" || value.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
            return bool.TryParse(value, out bool result) ? result : defaultValue;
        }
    }
}
