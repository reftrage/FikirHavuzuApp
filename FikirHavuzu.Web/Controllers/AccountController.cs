using FikirHavuzu.Business.Services;
using FikirHavuzu.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FikirHavuzu.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly KullaniciService _kullaniciService;

        public AccountController(KullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string mail, string tcKimlikNo)
        {
            var kullanici = await _kullaniciService.GirisYapAsync(mail, tcKimlikNo);
            if (kullanici != null)
            {
                HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
                HttpContext.Session.SetString("KullaniciAdSoyad", $"{kullanici.Ad} {kullanici.Soyad}");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "Geçersiz E-Posta, T.C. Kimlik No veya hesabınız pasif durumda!";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Kullanici kullanici)
        {
            var sonuc = await _kullaniciService.KayitOlAsync(kullanici);
            if (sonuc)
            {
                TempData["Basari"] = "Kayıt işlemi başarıyla tamamlandı. Giriş yapabilirsiniz.";
                return RedirectToAction("Login");
            }

            ViewBag.Hata = "Bu E-Posta adresi veya T.C. Kimlik No zaten sistemde kayıtlı!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}