using FikirHavuzu.Business.Services;
using FikirHavuzu.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FikirHavuzu.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly FikirService _fikirService;
        private readonly KullaniciService _kullaniciService;

        private const string AdminSifresi = "trtek";

        public AdminController(FikirService fikirService, KullaniciService kullaniciService)
        {
            _fikirService = fikirService;
            _kullaniciService = kullaniciService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string sifre)
        {
            if (sifre == AdminSifresi)
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Index");
            }

            ViewBag.Hata = "Hatalı yönetici şifresi girdiniz!";
            return View();
        }

        public async Task<IActionResult> Index(string? ara)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var fikirler = await _fikirService.TumFikirleriGetirAsync(ara);
            ViewBag.AramaKelimesi = ara;
            return View(fikirler);
        }

        [HttpPost]
        public async Task<IActionResult> Degerlendir(int id, string karar, string kararAciklamasi, int puan)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var sonuc = await _fikirService.FikirDegerlendirAsync(id, karar, kararAciklamasi, puan);
            if (sonuc)
            {
                TempData["AdminMesaj"] = "Fikir başarıyla değerlendirildi ve güncellendi!";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> FikirSil(int id)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var sonuc = await _fikirService.FikirSilAsync(id);
            if (sonuc)
            {
                TempData["AdminMesaj"] = "Fikir başarıyla sistemden silindi!";
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Kullanicilar()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var kullanicilar = await _kullaniciService.TumKullanicilariGetirAsync();

            // Her kullanıcının yetkilerini de taşıyalım
            var yetkiListesi = new Dictionary<int, KullaniciYetki>();
            foreach (var k in kullanicilar)
            {
                var y = await _kullaniciService.YetkiGetirByKullaniciIdAsync(k.Id);
                yetkiListesi.Add(k.Id, y);
            }
            ViewBag.Yetkiler = yetkiListesi;

            return View(kullanicilar);
        }

        [HttpPost]
        public async Task<IActionResult> DurumDegistir(int id)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var sonuc = await _kullaniciService.DurumDegistirAsync(id);
            if (sonuc)
            {
                TempData["AdminMesaj"] = "Kullanıcı durumu başarıyla değiştirildi!";
            }
            return RedirectToAction("Kullanicilar");
        }

        [HttpPost]
        public async Task<IActionResult> KullaniciGuncelle(Kullanici kullanici)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var sonuc = await _kullaniciService.KullaniciGuncelleAsync(kullanici);
            if (sonuc)
            {
                TempData["AdminMesaj"] = "Kullanıcı bilgileri başarıyla güncellendi!";
            }
            return RedirectToAction("Kullanicilar");
        }

        [HttpPost]
        public async Task<IActionResult> YetkiGuncelle(int kullaniciId, bool fikirDegerlendirme, bool yetkiEkleme, bool yetkiSilme)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            await _kullaniciService.YetkileriGuncelleAsync(kullaniciId, fikirDegerlendirme, yetkiEkleme, yetkiSilme);
            TempData["AdminMesaj"] = "Kullanıcı yetkileri başarıyla güncellendi!";

            return RedirectToAction("Kullanicilar");
        }

        [HttpPost]
        public async Task<IActionResult> KullaniciSil(int id)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var sonuc = await _kullaniciService.KullaniciSilAsync(id);
            if (sonuc)
            {
                TempData["AdminMesaj"] = "Kullanıcı sistemden tamamen silindi!";
            }
            return RedirectToAction("Kullanicilar");
        }

        public IActionResult AdminLogout()
        {
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("Login");
        }
    }
}