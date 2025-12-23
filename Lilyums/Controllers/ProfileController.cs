using Lilyums.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lilyums.Controllers
{
    /*
     *Giriş yapmış (Authenticated) kullanıcının kişisel alanını ve hesap yönetimini sağlar.
     * 1. YETKİLENDİRME VE GÜVENLİK (AUTHORIZATION):
     * Bu kontrolcü altındaki sayfalara sadece "Giriş Yapmış" kullanıcılar erişebilir. 
     * Session kontrolü yapılarak anonim erişim engellenir, böylece veri güvenliği sağlanır.
     * * 2. KİŞİYE ÖZEL VERİ GETİRME (FILTERING):
     * Veritabanından veri çekilirken global bir liste yerine, o anki oturum sahibinin 
     * ID'sine veya E-postasına göre filtreleme (Where şartı) yapılır. Böylece her kullanıcı 
     * izole bir şekilde sadece kendi sipariş geçmişini ve bilgilerini görüntüler.*/
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (email == null)
                return RedirectToAction("Login", "Account");

            var orders = _context.Orders
                .Where(o => o.UserEmail == email)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }
    }
}
