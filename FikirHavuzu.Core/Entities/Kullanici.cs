namespace FikirHavuzu.Core.Entities
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string Mail { get; set; } = string.Empty;
        public string TCKimlikNo { get; set; } = string.Empty;
        public string? SicilNumarasi { get; set; }
        public string? Telefon { get; set; }
        public bool AktifDurum { get; set; } = true;

        public List<Fikir>? Fikirler { get; set; }
    }
}