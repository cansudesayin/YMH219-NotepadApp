using System.Text;
using System.Text.Json;

namespace NotepadApp
{
    // Not listesini tutar; dosyaya kaydetme ve dosyadan yükleme işlerini yapar
    public class NotDeposu
    {
        private readonly string dosyaYolu;
        private static readonly JsonSerializerOptions jsonAyarlari =
            new JsonSerializerOptions { WriteIndented = true };

        public List<Not> Notlar { get; private set; } = new List<Not>();

        public string DosyaYolu => dosyaYolu;

        public NotDeposu(string dosyaYolu)
        {
            this.dosyaYolu = dosyaYolu;
        }

        // Notları JSON dosyasından yükler; kullanıcıya gösterilecek bir mesaj döndürür
        public string Yukle()
        {
            if (!File.Exists(dosyaYolu))
            {
                Notlar = new List<Not>();
                return "Kayıt dosyası bulunamadı, yeni bir not defteri başlatıldı.";
            }

            try
            {
                string json = File.ReadAllText(dosyaYolu, Encoding.UTF8);
                Notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
                return $"{Notlar.Count} not yüklendi.";
            }
            catch (JsonException)
            {
                // Bozuk dosyayı silmek yerine yedekliyoruz, veri tamamen kaybolmasın
                string yedek = dosyaYolu + ".bozuk";
                try { File.Copy(dosyaYolu, yedek, true); } catch (IOException) { }
                Notlar = new List<Not>();
                return $"Kayıt dosyası bozuk olduğu için okunamadı. Yedeği alındı: {yedek}";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Notlar = new List<Not>();
                return $"Kayıt dosyası okunamadı: {ex.Message}";
            }
        }

        // Tüm notları JSON olarak dosyaya yazar (klasör yoksa oluşturur)
        public void Kaydet()
        {
            string? klasor = Path.GetDirectoryName(dosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string json = JsonSerializer.Serialize(Notlar, jsonAyarlari);
            File.WriteAllText(dosyaYolu, json, Encoding.UTF8);
        }

        public void Ekle(Not not)
        {
            Notlar.Add(not);
        }

        public void Sil(Not not)
        {
            Notlar.Remove(not);
        }
    }
}