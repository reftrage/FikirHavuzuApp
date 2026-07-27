using FikirHavuzu.Core.Entities;
using FikirHavuzu.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace FikirHavuzu.Business.Services
{
    public class FikirService
    {
        private readonly AppDbContext _context;

        public FikirService(AppDbContext context)
        {
            _context = context;
        }

        // 1. Yeni Fikir Ekleme
        public async Task<bool> FikirEkleAsync(Fikir fikir)
        {
            await _context.Fikirler.AddAsync(fikir);
            await _context.SaveChangesAsync();
            return true;
        }

        // 2. Tüm Fikirleri Ekleyen Kullanıcı Bilgisiyle Beraber Listeleme ve Arama/Filtreleme
        public async Task<List<Fikir>> TumFikirleriGetirAsync(string? kelime = null)
        {
            var query = _context.Fikirler
                .Include(f => f.EkleyenKullanici)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(kelime))
            {
                kelime = kelime.ToLower();
                query = query.Where(f =>
                    f.Baslik.ToLower().Contains(kelime) ||
                    f.Konu.ToLower().Contains(kelime) ||
                    (f.EkleyenKullanici != null && (f.EkleyenKullanici.Ad + " " + f.EkleyenKullanici.Soyad).ToLower().Contains(kelime))
                );
            }

            return await query.ToListAsync();
        }

        // 3. Fikri Değerlendirme
        public async Task<bool> FikirDegerlendirAsync(int id, string karar, string kararAciklamasi, int puan)
        {
            var fikir = await _context.Fikirler.FindAsync(id);
            if (fikir == null) return false;

            fikir.Karar = karar;
            fikir.KararAciklamasi = kararAciklamasi;
            fikir.Puan = puan;

            await _context.SaveChangesAsync();
            return true;
        }

        // 4. Fikir Silme
        public async Task<bool> FikirSilAsync(int fikirId)
        {
            var fikir = await _context.Fikirler.FindAsync(fikirId);
            if (fikir == null) return false;

            _context.Fikirler.Remove(fikir);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}