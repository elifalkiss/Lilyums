using Lilyums.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lilyums.Controllers
{

   /* SINIF: AccountController
       AMAÇ: Kullanıcı işlemlerini(Kayıt, Giriş, Çıkış, Profil) yöneten ana merkezdir.

       NASIL ÇALIŞIR?
       1. Veritabanı bağlantısını(Dependency Injection) alarak çalışır.
       2. Kullanıcı giriş yaptığında bilgilerini ve ROLÜNÜ (Admin/User) Session'a (Hafızaya) yazar.
       3. Diğer sayfalarda bu Session bilgisine bakılarak güvenlik kontrolü yapılır.*/
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // REGISTER
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                ViewBag.Error = "Bu email zaten kayıtlı";
                return View();
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            HttpContext.Session.SetString("UserEmail", user.Email);
            return RedirectToAction("Index", "Products");
        }

        // LOGIN (TEK GET)

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // LOGIN (TEK POST)
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                
                HttpContext.Session.SetString("UserEmail", user.Email);
                string userRole = user.Role ?? "User";
                HttpContext.Session.SetString("UserRole", userRole);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Email veya şifre yanlış";
            return View();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Profile()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (email == null)
                return RedirectToAction("Login");

            var orders = _context.Orders
                .Where(o => o.UserEmail == email)
                .Include(o => o.Items)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

    }
}
