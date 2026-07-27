using FikirHavuzu.Core.Entities;
using FikirHavuzu.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace FikirHavuzu.Business.Services
{
    public class KullaniciService
    {
        private readonly AppDbContext _context;

        public KullaniciService(AppDbContext context)
        {
            _context = context;
        }

        // 1. Kayıt Ol / Kullanıcı Ekle
        public async Task<bool> KayitOlAsync(Kullanici kullanici)
        {
            var varMi = await _context.Kullanicilar.AnyAsync(k => k.Mail == kullanici.Mail || k.TCKimlikNo == kullanici.TCKimlikNo);
            if (varMi) return false;

            await _context.Kullanicilar.AddAsync(kullanici);
            await _context.SaveChangesAsync();

            // Varsayılan yetki kaydı oluştur
            var yeniYetki = new KullaniciYetki
            {
                KullaniciId = kullanici.Id,
                FikirDegerlendirmeYetkisi = false,
                YetkiEklemeYetkisi = false,
                YetkiSilmeYetkisi = false
            };
            await _context.KullaniciYetkileri.AddAsync(yeniYetki);
            await _context.SaveChangesAsync();

            return true;
        }

        // 2. Giriş Yap
        public async Task<Kullanici?> GirisYapAsync(string mail, string tcKimlikNo)
        {
            return await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Mail == mail && k.TCKimlikNo == tcKimlikNo && k.AktifDurum);
        }

        // 3. Tüm Kullanıcıları Listeleme
        public async Task<List<Kullanici>> TumKullanicilariGetirAsync()
        {
            return await _context.Kullanicilar.ToListAsync();
        }

        // 4. Kullanıcı Durumu Değiştirme (Aktif / Pasif)
        public async Task<bool> DurumDegistirAsync(int id)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(id);
            if (kullanici == null) return false;

            kullanici.AktifDurum = !kullanici.AktifDurum;
            await _context.SaveChangesAsync();
            return true;
        }

        // 5. Kullanıcı Bilgilerini Güncelleme
        public async Task<bool> KullaniciGuncelleAsync(Kullanici guncelKullanici)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(guncelKullanici.Id);
            if (kullanici == null) return false;

            kullanici.Ad = guncelKullanici.Ad;
            kullanici.Soyad = guncelKullanici.Soyad;
            kullanici.Mail = guncelKullanici.Mail;
            kullanici.Telefon = guncelKullanici.Telefon;
            kullanici.SicilNumarasi = guncelKullanici.SicilNumarasi;
            kullanici.TCKimlikNo = guncelKullanici.TCKimlikNo;

            await _context.SaveChangesAsync();
            return true;
        }

        // 6. Kullanıcı Silme
        public async Task<bool> KullaniciSilAsync(int id)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(id);
            if (kullanici == null) return false;

            _context.Kullanicilar.Remove(kullanici);
            await _context.SaveChangesAsync();
            return true;
        }

        // 7. Kullanıcı Yetkisi Getirme
        public async Task<KullaniciYetki> YetkiGetirByKullaniciIdAsync(int kullaniciId)
        {
            var yetki = await _context.KullaniciYetkileri.FirstOrDefaultAsync(y => y.KullaniciId == kullaniciId);
            if (yetki == null)
            {
                yetki = new KullaniciYetki { KullaniciId = kullaniciId };
                await _context.KullaniciYetkileri.AddAsync(yetki);
                await _context.SaveChangesAsync();
            }
            return yetki;
        }

        // 8. Kullanıcı Yetkilerini Güncelleme (Gereksinim 3.1 & 3.2)
        public async Task<bool> YetkileriGuncelleAsync(int kullaniciId, bool fikirDegerlendirme, bool yetkiEkleme, bool yetkiSilme)
        {
            var yetki = await YetkiGetirByKullaniciIdAsync(kullaniciId);
            yetki.FikirDegerlendirmeYetkisi = fikirDegerlendirme;
            yetki.YetkiEklemeYetkisi = yetkiEkleme;
            yetki.YetkiSilmeYetkisi = yetkiSilme;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}