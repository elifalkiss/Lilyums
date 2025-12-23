using Lilyums.Helpers;
using Lilyums.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lilyums.Controllers
{
    /* Müşterinin alışveriş sepeti işlemlerini (Ekleme, Silme, Görüntüleme) yönetir.
     * 1. STATE MANAGEMENT (DURUM YÖNETİMİ):
     * HTTP protokolü doğası gereği "unutkan" (Stateless) olduğu için, kullanıcı sayfalar 
     * arasında gezerken sepet verisini kaybetmemek adına "Session" (Oturum) mekanizması kullanılır.
     * * 2. JSON SERIALIZATION (SERİLEŞTİRME):
     * Sepet nesnesi (List<CartItem>) karmaşık bir yapı olduğu için, Session'a doğrudan 
     * kaydedilemez. Bu nedenle veriyi kaydederken JSON formatına (String'e) çevirip saklıyoruz,
     * okurken tekrar nesneye çeviriyoruz (Deserialize).
     * * 3. İŞLEYİŞ:
     * - Ürün eklendiğinde önce Session'daki mevcut sepet kontrol edilir.
     * - Ürün zaten varsa adedi artırılır, yoksa yeni satır olarak eklenir.
     * - Son hal tekrar JSON olarak paketlenip Session'a geri yazılır. */
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        //  SEPET SAYFASI
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart")
                       ?? new List<CartItem>();

            return View(cart);
        }

        //  AJAX İLE SEPETE EKLE
        [HttpPost]
        public IActionResult AddToCart(int productId, string returnUrl)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (userEmail == null)
            {
                return Json(new { loginRequired = true });
            }

            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
                return NotFound();

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart")
                       ?? new List<CartItem>();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);

            if (existingItem != null)
                existingItem.Quantity++;
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Quantity = 1
                });
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return Json(new { success = true });
        }

        

        //  SEPETTEN SİL
        
        public IActionResult Remove(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart")
                       ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Increase(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                item.Quantity++;
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult Decrease(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return Json(new { success = true });
        }
        [HttpPost]
        public IActionResult UpdateNote(int productId, string note)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null) return RedirectToAction("Index");

            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                item.Note = note;
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction("Index");
        }

        public IActionResult CompleteOrder()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (email == null) return RedirectToAction("Login", "Account");

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null || !cart.Any()) return RedirectToAction("Index");

            var order = new Order
            {
                UserEmail = email,
                TotalPrice = cart.Sum(x => x.Price * x.Quantity),
                Items = cart.Select(x => new OrderItem
                {
                    ProductId = x.ProductId,
                    ProductName = x.Name,
                    Price = x.Price,
                    Quantity = x.Quantity,
                    Note = x.Note
                }).ToList()
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Profile", "Account");


        }

    }
}
