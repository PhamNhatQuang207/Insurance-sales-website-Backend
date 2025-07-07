// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using BIC_be.Models; // Đảm bảo import namespace của Product model của bạn

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Slug)
            .IsUnique();


        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1, 
                ProductName = "Bảo hiểm Trách nhiệm Dân sự Chủ xe ô tô",
                Slug = "bao-hiem-trach-nhiem-dan-su-chu-xe-o-to",
                Description = "Bảo hiểm bắt buộc cho chủ xe ô tô theo quy định pháp luật.",
                Content = "<h2>Giới thiệu về Bảo hiểm TNDS ô tô</h2><p>Đây là loại hình bảo hiểm bắt buộc đối với chủ xe cơ giới đang lưu hành tại Việt Nam.</p><p>Mục đích nhằm bảo vệ tài chính cho bên thứ ba khi xảy ra tai nạn do lỗi của chủ xe.</p>",
                ImageUrl = "https://example.com/images/tnds-oto.jpg",
                SortOrder = 1,
                CreatedAt = DateTime.Now,
                CreatedBy = "Admin",
                Status = 1,
                Price = 500000.00m, // Thêm 'm' cho giá trị decimal
                ProductCode = "TNDS-OTO-001",
                ShortTitle = "Bảo hiểm TNDS Ô tô",
                Benefits = "<ul><li>Bồi thường thiệt hại về người và tài sản cho bên thứ ba.</li><li>Hỗ trợ chi phí pháp lý.</li></ul>",
                PremiumTable = "<p>Biểu phí phụ thuộc vào loại xe và mục đích sử dụng. Vui lòng liên hệ để được tư vấn chi tiết.</p>",
                CompensationInfo = "<p>Quy trình bồi thường nhanh chóng, hỗ trợ 24/7. Cần cung cấp đầy đủ giấy tờ theo quy định.</p>",
                RulesAndForms = "<p>Quy tắc và biểu mẫu có sẵn trên website hoặc tại văn phòng.</p>",
                PaymentTerms = "<p>Thanh toán trực tuyến hoặc tại các điểm giao dịch.</p>",
                TargetAudience = "<p>Tất cả các chủ xe cơ giới (ô tô, xe máy, xe tải, v.v.) đang lưu hành tại Việt Nam.</p>",
                CoverageScope = "<p>Áp dụng trên lãnh thổ Việt Nam.</p>",
                WaitingPeriod = "<p>Không có thời gian chờ áp dụng với bảo hiểm bắt buộc này.</p>",
                IsDeleted = false
            },
            new Product
            {
                Id = 2, 
                ProductName = "Bảo hiểm Du lịch Quốc tế",
                Slug = "bao-hiem-du-lich-quoc-te",
                Description = "An tâm khám phá thế giới với bảo hiểm toàn diện cho chuyến đi của bạn.",
                Content = "<h2>Tận hưởng chuyến đi không lo lắng</h2><p>Bảo hiểm du lịch quốc tế giúp bạn an tâm trên mọi hành trình, bảo vệ bạn trước các rủi ro không mong muốn.</p>",
                ImageUrl = "https://example.com/images/travel-insurance.jpg",
                SortOrder = 2,
                CreatedAt = DateTime.Now,
                CreatedBy = "Admin",
                Status = 1,
                Price = 1500000.00m,
                ProductCode = "DLQT-002",
                ShortTitle = "Bảo hiểm Du lịch",
                Benefits = "<ul><li>Chi phí y tế nước ngoài.</li><li>Hủy, hoãn chuyến bay.</li><li>Mất mát hành lý.</li><li>Trách nhiệm cá nhân.</li></ul>",
                PremiumTable = "<p>Biểu phí đa dạng tùy thuộc vào thời gian chuyến đi, điểm đến và gói bảo hiểm lựa chọn.</p>",
                CompensationInfo = "<p>Thông báo sự cố trong vòng 24h. Cung cấp giấy tờ liên quan để được bồi thường.</p>",
                RulesAndForms = "<p>Tải về quy tắc và điều khoản chi tiết trên cổng thông tin khách hàng.</p>",
                PaymentTerms = "<p>Thanh toán linh hoạt qua thẻ tín dụng, chuyển khoản ngân hàng.</p>",
                TargetAudience = "<p>Cá nhân và gia đình có nhu cầu đi du lịch, công tác nước ngoài.</p>",
                CoverageScope = "<p>Toàn cầu, ngoại trừ một số khu vực có cảnh báo du lịch.</p>",
                WaitingPeriod = "<p>Có thời gian chờ nhất định đối với một số quyền lợi.</p>",
                IsDeleted = false
            }
        );
    }
}