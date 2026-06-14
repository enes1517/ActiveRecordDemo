using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ActiveRecordDemo.Models
{
    /// <summary>
    /// Product — Active Record modeli
    /// ================================
    /// Bu model kendi CRUD işlemlerini kendisi yapar:
    ///   product.Save()   → INSERT veya UPDATE
    ///   product.Delete() → DELETE
    ///   Product.All()    → SELECT * FROM Products
    ///   Product.Find(1)  → SELECT * FROM Products WHERE Id = 1
    /// </summary>
    public class Product : ActiveRecordBase<Product>
    {
        [Required(ErrorMessage = "Ürün adı zorunludur")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fiyat zorunludur")]
        [Range(0.01, 999999.99, ErrorMessage = "Fiyat 0'dan büyük olmalıdır")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stok negatif olamaz")]
        public int Stock { get; set; }

        public bool IsActive { get; set; } = true;

        // İlişki: Bir ürün bir kategoriye aittir
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public DateTime? LastPriceUpdate { get; set; }

        // ═══════════════════════════════════════
        //  ACTIVE RECORD LIFECYCLE HOOKS DEMO
        // ═══════════════════════════════════════
        protected override void BeforeSave()
        {
            // Demo: Model kaydedilmeden hemen önce tetiklenir.
            // İş kurallarını (business rules) modelin içine gömüyoruz.
            LastPriceUpdate = DateTime.Now;
        }

        // ═══════════════════════════════════════
        //  ACTIVE RECORD: İŞ MANTIĞI (Business Logic)
        //  Bu metodlar modelin içinde — Active Record'un farkı bu!
        // ═══════════════════════════════════════

        /// <summary>Ürün stokta mı?</summary>
        public bool IsInStock => Stock > 0;

        /// <summary>Fiyat formatı (₺)</summary>
        public string FormattedPrice => $"₺{Price:N2}";

        /// <summary>Stok durumunu etiket olarak döndürür</summary>
        public string StockStatus => Stock switch
        {
            0 => "Tükendi",
            <= 10 => "Az Stok",
            _ => "Stokta"
        };

        // ─── Custom Active Record Sorguları ───

        /// <summary>Aktif ürünleri getirir</summary>
        public static List<Product> Active()
        {
            return Where(p => p.IsActive);
        }

        /// <summary>Stokta olan ürünleri getirir</summary>
        public static List<Product> InStock()
        {
            return Where(p => p.Stock > 0 && p.IsActive);
        }

        /// <summary>Kategoriye göre filtreler</summary>
        public static List<Product> ByCategory(int categoryId)
        {
            return Where(p => p.CategoryId == categoryId);
        }

        /// <summary>Fiyat aralığına göre filtreler</summary>
        public static List<Product> ByPriceRange(decimal min, decimal max)
        {
            return Where(p => p.Price >= min && p.Price <= max);
        }

        /// <summary>Stok düşür (satış işlemi)</summary>
        public Product Sell(int quantity)
        {
            if (quantity > Stock)
                throw new InvalidOperationException($"Yetersiz stok! Mevcut: {Stock}, İstenen: {quantity}");

            Stock -= quantity;
            return Save(); // Kendini günceller
        }
    }
}
