namespace IstikbalOdaTasarimAsistani.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; }
        public string Eposta { get; set; }
        public string SifreHash { get; set; }
        public string Role { get; set; }
    }
}
