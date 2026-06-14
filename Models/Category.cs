using System.ComponentModel.DataAnnotations;

namespace ActiveRecordDemo.Models
{
    /// <summary>
    /// Category — Active Record modeli
    /// Kendi kendini kaydeder, siler, sorgular.
    /// </summary>
    public class Category : ActiveRecordBase<Category>
    {
        [Required(ErrorMessage = "Kategori adı zorunludur")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        // İlişki: Bir kategorinin birçok ürünü olabilir (One-to-Many)
        public List<Product> Products { get; set; } = new();

        // ─── Active Record: İş mantığı da model içinde ───
        public int ProductCount => Products?.Count ?? 0;
    }
}
