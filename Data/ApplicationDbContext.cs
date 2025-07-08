// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Models; // Đảm bảo import namespace của Product model của bạn
namespace MyInsuranceApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Slug)
                .IsUnique();
        }
    }
}