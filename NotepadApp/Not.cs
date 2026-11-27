namespace NotepadApp
{
    // Tek bir notu temsil eder; JSON dosyasına bu haliyle serileştirilir
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        // ListBox'ta görünecek metin
        public override string ToString()
        {
            return $"{Baslik}   ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}