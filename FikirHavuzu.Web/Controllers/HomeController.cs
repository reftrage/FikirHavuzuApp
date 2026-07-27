using FikirHavuzu.Business.Services;
using FikirHavuzu.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FikirHavuzu.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly FikirService _fikirService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HomeController(FikirService fikirService, IWebHostEnvironment webHostEnvironment)
        {
            _fikirService = fikirService;
            _webHostEnvironment = webHostEnvironment;
        }

        // Personel Ana Sayfası (Kendi Fikirleri)
        public async Task<IActionResult> Index(string? ara)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null) return RedirectToAction("Login", "Account");

            var tumFikirler = await _fikirService.TumFikirleriGetirAsync(ara);
            var kullaniciFikirleri = tumFikirler.Where(f => f.EkleyenKullaniciId == kullaniciId).ToList();

            ViewBag.AramaKelimesi = ara;
            return View(kullaniciFikirleri);
        }

        // Fikir ve Doküman Yükleme (File Upload)
        [HttpPost]
        public async Task<IActionResult> FikirEkle(Fikir fikir, IFormFile? dokuman)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null) return RedirectToAction("Login", "Account");

            // Dosya yükleme işlemi
            if (dokuman != null && dokuman.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + dokuman.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dokuman.CopyToAsync(fileStream);
                }

                fikir.DosyaYolu = uniqueFileName;
            }

            fikir.EkleyenKullaniciId = kullaniciId.Value;
            fikir.Karar = "Beklemede";

            await _fikirService.FikirEkleAsync(fikir);
            TempData["FikirMesaj"] = "Fikriniz ve dokümanınız başarıyla havuza eklendi!";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> FikirSil(int id)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null) return RedirectToAction("Login", "Account");

            var tumFikirler = await _fikirService.TumFikirleriGetirAsync();
            var fikir = tumFikirler.FirstOrDefault(f => f.Id == id && f.EkleyenKullaniciId == kullaniciId);

            if (fikir != null && fikir.Karar == "Beklemede")
            {
                await _fikirService.FikirSilAsync(id);
                TempData["FikirMesaj"] = "Fikriniz başarıyla silindi.";
            }

            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}