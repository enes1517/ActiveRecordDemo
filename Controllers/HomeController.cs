using Microsoft.AspNetCore.Mvc;
using ActiveRecordDemo.Models;
using ActiveRecordDemo.Data;
using System.Diagnostics;

namespace ActiveRecordDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        // Data Mapper (EF Core) için Context enjekte ediliyor.
        // Active Record için buna gerek yoktur, model kendini yönetir.
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Active Record ile istatistikler
            ViewBag.ProductCount = Product.Count();
            ViewBag.CategoryCount = Category.Count();
            ViewBag.ActiveProducts = Product.Active().Count;
            ViewBag.InStockProducts = Product.InStock().Count;
            return View();
        }

        public IActionResult Performance()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RunBenchmark()
        {
            int recordCount = 500;
            var stopwatch = new Stopwatch();

            // 1. ACTIVE RECORD TESTİ
            // Her model kendini kaydeder (BeforeSave hook vb. çalışır)
            stopwatch.Start();
            for (int i = 0; i < recordCount; i++)
            {
                var arProduct = new Product 
                { 
                    Name = $"AR Product {i}", 
                    Price = 100, 
                    Stock = 10, 
                    CategoryId = 1 
                };
                arProduct.Save();
            }
            stopwatch.Stop();
            long activeRecordTime = stopwatch.ElapsedMilliseconds;

            // 2. DATA MAPPER (EF CORE) TESTİ
            // Tüm nesneler Context'e eklenir, topluca kaydedilir (Unit of Work)
            stopwatch.Restart();
            var dmProducts = new List<Product>();
            for (int i = 0; i < recordCount; i++)
            {
                var dmProduct = new Product 
                { 
                    Name = $"DM Product {i}", 
                    Price = 100, 
                    Stock = 10, 
                    CategoryId = 1 
                };
                dmProducts.Add(dmProduct);
            }
            _context.Products.AddRange(dmProducts);
            _context.SaveChanges();
            stopwatch.Stop();
            long dataMapperTime = stopwatch.ElapsedMilliseconds;

            return Json(new { 
                success = true, 
                recordCount = recordCount,
                activeRecordTimeMs = activeRecordTime, 
                dataMapperTimeMs = dataMapperTime 
            });
        }
    }
}
