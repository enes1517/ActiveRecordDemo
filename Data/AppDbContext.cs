using Microsoft.EntityFrameworkCore;

namespace ActiveRecordDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Models.Product> Products => Set<Models.Product>();
        public DbSet<Models.Category> Categories => Set<Models.Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data — demo için başlangıç verileri
            modelBuilder.Entity<Models.Category>().HasData(
                new Models.Category { Id = 1, Name = "Elektronik", Description = "Elektronik ürünler" },
                new Models.Category { Id = 2, Name = "Giyim", Description = "Giyim ürünleri" },
                new Models.Category { Id = 3, Name = "Kitap", Description = "Kitaplar ve dergiler" },
                new Models.Category { Id = 4, Name = "Ev & Yaşam", Description = "Ev aletleri ve mobilya" },
                new Models.Category { Id = 5, Name = "Aksesuar", Description = "Takı, saat ve gözlük" }
            );

            modelBuilder.Entity<Models.Product>().HasData(
                new Models.Product { Id = 1, Name = "Laptop Pro M2", Price = 45999.99m, Stock = 15, IsActive = true, CategoryId = 1 },
                new Models.Product { Id = 2, Name = "Gürültü Engelleyici Kulaklık", Price = 4499.90m, Stock = 50, IsActive = true, CategoryId = 1 },
                new Models.Product { Id = 3, Name = "Basic Beyaz T-Shirt", Price = 399.90m, Stock = 100, IsActive = true, CategoryId = 2 },
                new Models.Product { Id = 4, Name = "Clean Architecture - Robert C. Martin", Price = 489.00m, Stock = 30, IsActive = true, CategoryId = 3 },
                new Models.Product { Id = 5, Name = "Akıllı Saat Series 8", Price = 12999.00m, Stock = 0, IsActive = false, CategoryId = 1 },
                new Models.Product { Id = 6, Name = "Tasarımcı Kitaplığı", Price = 3450.00m, Stock = 5, IsActive = true, CategoryId = 4 },
                new Models.Product { Id = 7, Name = "Güneş Gözlüğü UV400", Price = 1200.00m, Stock = 25, IsActive = true, CategoryId = 5 },
                new Models.Product { Id = 8, Name = "Mekanik Klavye RGB", Price = 2100.00m, Stock = 8, IsActive = true, CategoryId = 1 }
            );
        }
    }
}
