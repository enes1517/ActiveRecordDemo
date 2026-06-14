using Microsoft.AspNetCore.Mvc;
using ActiveRecordDemo.Models;

namespace ActiveRecordDemo.Controllers
{
    public class ProductsController : Controller
    {
        // ═══════════════════════════════════════════════════════
        //  DİKKAT: Burada DbContext veya Repository YOK!
        //  Active Record'da model kendini yönetir.
        //  Controller sadece modelin metodlarını çağırır.
        // ═══════════════════════════════════════════════════════

        // GET /Products
        public IActionResult Index(int? categoryId)
        {
            List<Product> products;

            if (categoryId.HasValue)
                products = Product.ByCategory(categoryId.Value);
            else
                products = Product.All();

            ViewBag.Categories = Category.All();
            ViewBag.SelectedCategory = categoryId;
            return View(products);
        }

        // GET /Products/Details/5
        public IActionResult Details(int id)
        {
            var product = Product.Find(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET /Products/Create
        public IActionResult Create()
        {
            ViewBag.Categories = Category.All();
            return View();
        }

        // POST /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                // Active Record: Ürün kendini kaydediyor!
                product.Save();
                TempData["Success"] = $"'{product.Name}' başarıyla eklendi!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = Category.All();
            return View(product);
        }

        // GET /Products/Edit/5
        public IActionResult Edit(int id)
        {
            var product = Product.Find(id);
            if (product == null) return NotFound();
            ViewBag.Categories = Category.All();
            return View(product);
        }

        // POST /Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Active Record: Ürün kendini güncelliyor!
                product.Save();
                TempData["Success"] = $"'{product.Name}' başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = Category.All();
            return View(product);
        }

        // POST /Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var product = Product.Find(id);
            if (product == null) return NotFound();

            // Active Record: Ürün kendini siliyor!
            product.Delete();
            TempData["Success"] = "Ürün başarıyla silindi!";
            return RedirectToAction(nameof(Index));
        }

        // POST /Products/Sell/5
        [HttpPost]
        public IActionResult Sell(int id, int quantity)
        {
            var product = Product.Find(id);
            if (product == null) return NotFound();

            try
            {
                // Active Record: Ürün kendi iş mantığını çalıştırıyor!
                product.Sell(quantity);
                TempData["Success"] = $"{quantity} adet '{product.Name}' satıldı! Kalan stok: {product.Stock}";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
