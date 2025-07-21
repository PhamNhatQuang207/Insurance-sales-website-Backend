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

        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Slug)
                .IsUnique();
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.G_Id)
                .HasConstraintName("FK_mybic_products_mybic_category");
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
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.Items)
                .WithOne()
                .HasForeignKey(ci => ci.CartId)
                .HasConstraintName("FK_CartItems_Cart");
            modelBuilder.Entity<CartItem>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .HasConstraintName("FK_CartItems_Products");
        }
    }
}