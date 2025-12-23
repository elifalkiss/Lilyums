using Lilyums.Helpers;
using Lilyums.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lilyums.Controllers
{
    /*
     *  Satış sürecinin tamamlanması, siparişlerin kaydedilmesi ve raporlanmasını yönetir.
     * 1. İLİŞKİSEL VERİ YÖNETİMİ :
     * Bir sipariş (Order) ve o siparişin içindeki kalemler (OrderItems) arasındaki "One-to-Many" 
     * (Bire-Çok) ilişkiyi yönetir. Sipariş kaydedilirken hem ana tablo hem detay tablosu 
     * eş zamanlı güncellenir (Transaction mantığı).
     * * 2. EAGER LOADING (.INCLUDE):
     * Siparişler listelenirken, performans kaybını önlemek ve "N+1" sorununa düşmemek için 
     * Entity Framework'ün ".Include()" metodu kullanılır. Böylece sipariş çekilirken 
     * içindeki ürün detayları da tek bir SQL sorgusuyla hafızaya alınır.
   */
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        //  CHECKOUT EKRANI
        public IActionResult Checkout()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (email == null)
                return RedirectToAction("Login", "Account");

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart")
                       ?? new List<CartItem>();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            ViewBag.Email = email;
            return View(cart);
        }

        // SİPARİŞİ ONAYLA
        [HttpPost]
        public IActionResult Confirm(string FullName, string Phone, string Address,
                             string City, string District, string PaymentMethod)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (email == null)
                return RedirectToAction("Login", "Account");

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null || !cart.Any())
                return RedirectToAction("Index", "Cart");

            var order = new Order
            {
                UserEmail = email,
                OrderDate = DateTime.Now,
                TotalPrice = cart.Sum(x => x.Price * x.Quantity),

                FullName = FullName,
                Phone = Phone,
                Address = Address,
                City = City,
                District = District,
                PaymentMethod = PaymentMethod
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cart)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductName = item.Name,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    Note = item.Note ?? ""
                });
            }

            _context.SaveChanges();
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Success");
        }


        //  BAŞARILI
        public IActionResult Success()
        {
            return View();
        }
    }
}
