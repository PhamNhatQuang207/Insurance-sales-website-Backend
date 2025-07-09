// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Models; 
namespace MyInsuranceApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<Order> Orders { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Slug)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .Property(o => o.TimeCreate)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Order>()
                .Property(o => o.PaymentStatus)
                .HasDefaultValue("Pending");

             modelBuilder.Entity<Order>()
                .HasOne<Product>() 
                .WithMany()        
                .HasForeignKey(o => o.ProductId) 
                .HasConstraintName("FK_Orders_mybic_products");
        }
    }
}