using Microsoft.EntityFrameworkCore;
using ActiveRecordDemo.Data;

namespace ActiveRecordDemo.Models
{
    /// <summary>
    /// Active Record Base Class
    /// ========================
    /// Bu sınıf Active Record deseninin temelini oluşturur.
    /// Her model, kendi CRUD işlemlerini doğrudan kendi üzerinden yapar.
    /// Klasik .NET'te Entity Framework "Data Mapper" kullanır,
    /// burada onu "Active Record" desenine dönüştürüyoruz.
    /// </summary>
    public abstract class ActiveRecordBase<T> where T : ActiveRecordBase<T>
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // ─── Static DbContext accessor ───
        private static IServiceProvider? _serviceProvider;

        public static void Configure(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected static AppDbContext GetContext()
        {
            if (_serviceProvider == null)
                throw new InvalidOperationException("ServiceProvider yapılandırılmamış! Program.cs'de Configure çağırın.");

            var scope = _serviceProvider.CreateScope();
            return scope.ServiceProvider.GetRequiredService<AppDbContext>();
        }

        // ═══════════════════════════════════════
        //  ACTIVE RECORD LIFECYCLE HOOKS
        // ═══════════════════════════════════════
        protected virtual void BeforeSave() { }
        protected virtual void AfterSave() { }
        protected virtual void BeforeDelete() { }
        protected virtual void AfterDelete() { }

        // ═══════════════════════════════════════
        //  ACTIVE RECORD CRUD İŞLEMLERİ
        // ═══════════════════════════════════════

        /// <summary>CREATE — Kendini veritabanına kaydeder</summary>
        public T Save()
        {
            BeforeSave(); // Kanca: Kaydetmeden önce

            var context = GetContext();
            if (Id == 0)
            {
                CreatedAt = DateTime.Now;
                UpdatedAt = DateTime.Now;
                context.Set<T>().Add((T)this);
            }
            else
            {
                UpdatedAt = DateTime.Now;
                context.Set<T>().Update((T)this);
            }
            context.SaveChanges();

            AfterSave(); // Kanca: Kaydettikten sonra
            return (T)this;
        }

        /// <summary>DELETE — Kendini veritabanından siler</summary>
        public void Delete()
        {
            BeforeDelete(); // Kanca: Silmeden önce

            var context = GetContext();
            context.Set<T>().Remove((T)this);
            context.SaveChanges();

            AfterDelete(); // Kanca: Sildikten sonra
        }

        // ═══════════════════════════════════════
        //  ACTIVE RECORD SORGULAMA (Static)
        // ═══════════════════════════════════════

        /// <summary>Tüm kayıtları getirir</summary>
        public static List<T> All()
        {
            var context = GetContext();
            return context.Set<T>().ToList();
        }

        /// <summary>ID ile tek kayıt bulur</summary>
        public static T? Find(int id)
        {
            var context = GetContext();
            return context.Set<T>().Find(id);
        }

        /// <summary>Koşula göre filtreler</summary>
        public static List<T> Where(Func<T, bool> predicate)
        {
            var context = GetContext();
            return context.Set<T>().Where(predicate).ToList();
        }

        /// <summary>Koşula uyan ilk kaydı bulur</summary>
        public static T? FirstOrDefault(Func<T, bool> predicate)
        {
            var context = GetContext();
            return context.Set<T>().FirstOrDefault(predicate);
        }

        /// <summary>Toplam kayıt sayısı</summary>
        public static int Count()
        {
            var context = GetContext();
            return context.Set<T>().Count();
        }
    }
}
