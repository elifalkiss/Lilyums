using System.Diagnostics;
using Lilyums.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lilyums.Controllers
{
    /*  A Uygulamanýn varsayýlan giriþ noktasý (Entry Point) ve karþýlama merkezidir.
     Web projesi ayaða kalktýðýnda routing (yönlendirme) mekanizmasý aksi belirtilmedikçe 
      trafiði varsayýlan olarak bu sýnýfýn 'Index' metoduna yönlendirir. Ana sayfada gösterilecek 
     vitrin ürünleri, slider verileri veya öne çýkan içerikler veritabanýndan burada çekilip 
      View katmanýna taþýnýr. Ayrýca genel statik sayfalar (Privacy) ve merkezi Hata Yönetimi 
      (Error Handling/ResponseCache) iþlemleri de bu kontrolcü üzerinden yönetilir.
    */
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
