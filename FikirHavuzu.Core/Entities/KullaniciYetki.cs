namespace FikirHavuzu.Core.Entities
{
    public class KullaniciYetki
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        // Word Dokümanında İstenen 3 Yetki Türü
        public bool FikirDegerlendirmeYetkisi { get; set; } = false;
        public bool YetkiEklemeYetkisi { get; set; } = false;
        public bool YetkiSilmeYetkisi { get; set; } = false;
    }
}