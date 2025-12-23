using Lilyums.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Lilyums.Models.Product;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Lilyums.Controllers
{
   /* Uygulamanın temel veri birimi olan "Ürünlerin" tüm yaşam döngüsünü(CRUD) yönetir.
     * 1. VERİ YÖNETİMİ(CRUD):
      Admin yetkisiyle yeni ürün ekleme(Create), güncelleme(Update) ve silme(Delete)
      işlemleri burada gerçekleşir.Veritabanı bütünlüğü için Entity Framework kullanılır.
     ** 2. FİLTRELEME VE ARAMA (LINQ):
      Index metodunda, kullanıcıdan gelen arama kelimelerine göre (SearchString) dinamik 
      LINQ sorguları çalıştırılır. "Where" ve "Contains" metotları sayesinde veritabanından
      sadece ilgili sonuçlar çekilerek performans optimizasyonu sağlanır.
   
    */

    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Liste
        public IActionResult Index(
     string searchString,
     string category,
     decimal? minPrice,
     decimal? maxPrice)
        {
            var urunler = _context.Products.AsQueryable();

            //  ARAMA
            if (!string.IsNullOrEmpty(searchString))
            {
                urunler = urunler.Where(x => x.Name.Contains(searchString));
            }

            //  KATEGORİ
            if (!string.IsNullOrEmpty(category))
            {
                urunler = urunler.Where(x => x.Category.ToLower() == category.ToLower());
            }

            //  MİN FİYAT
            if (minPrice.HasValue)
            {
                urunler = urunler.Where(x => x.Price >= minPrice.Value);
            }

            //  MAX FİYAT
            if (maxPrice.HasValue)
            {
                urunler = urunler.Where(x => x.Price <= maxPrice.Value);
            }

            return View(urunler.ToList());
        }




        // Form
        public IActionResult Create()
        {
            // Güvenlik: Admin değilse girmesin
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // POST: Products/Create
        // Formdan gelen veriler buraya düşer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!IsAdmin())
                return RedirectToAction("Index");

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        // GET: Products/Edit/5
        public IActionResult Edit(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index");

            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            return View(product);
        }


        // GET: Products/Delete/5
        public IActionResult Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index");

            var product = _context.Products.FirstOrDefault(x => x.Id == id);
            if (product == null)
                return RedirectToAction("Index");

            var category = product.Category?.ToLower();

            _context.Products.Remove(product);
            _context.SaveChanges();

            if (category == "canli")
                return RedirectToAction("Canli");

            if (category == "buket")
                return RedirectToAction("Buket");

            return RedirectToAction("Index");
        }



        // POST: Products/Edit/5

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (!IsAdmin())
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(product);

            var mevcutUrun = _context.Products.FirstOrDefault(x => x.Id == product.Id);
            if (mevcutUrun == null)
                return NotFound();

            mevcutUrun.Name = product.Name;
            mevcutUrun.Price = product.Price;
            mevcutUrun.Description = product.Description;
            mevcutUrun.Category = product.Category;
            mevcutUrun.ImageUrl = string.IsNullOrWhiteSpace(product.ImageUrl)
                ? mevcutUrun.ImageUrl
                : product.ImageUrl;

            _context.SaveChanges();

            if (mevcutUrun.Category.ToLower() == "canli")
                return RedirectToAction("Canli");

            if (mevcutUrun.Category.ToLower() == "buket")
                return RedirectToAction("Buket");

            return RedirectToAction("Index");
        }
        public IActionResult Canli()
        {
            var canliUrunler = _context.Products
                .Where(x => x.Category.Trim().ToLower() == "canli")
                .ToList();

            return View("Index", canliUrunler);
        }


        public IActionResult Buket()
        {
            var buketUrunler = _context.Products
                .Where(x => x.Category.Trim().ToLower() == "buket")
                .ToList();

            return View("Index", buketUrunler);
        }

        public IActionResult Details(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }






    }
}
