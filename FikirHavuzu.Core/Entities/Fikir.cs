namespace FikirHavuzu.Core.Entities
{
    public class Fikir
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Konu { get; set; } = string.Empty;
        public string AmaclananFayda { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        public string? DosyaYolu { get; set; } // Yüklenen doküman dosyası
        public string Karar { get; set; } = "Beklemede";
        public string? KararAciklamasi { get; set; }
        public int Puan { get; set; } = 0;

        public int EkleyenKullaniciId { get; set; }
        public Kullanici? EkleyenKullanici { get; set; }
    }
}