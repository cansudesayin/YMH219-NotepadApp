using System.Text;
using System.Text.Json;

namespace NotepadApp
{
    // Not listesini tutar; dosyaya kaydetme, dosyadan yükleme, arama ve dışa aktarma işlerini yapar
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

        // Başlıkta veya içerikte arar (büyük/küçük harf duyarsız); en son düzenlenen en üstte
        public List<Not> Ara(string metin)
        {
            IEnumerable<Not> sonuc = Notlar;

            if (!string.IsNullOrWhiteSpace(metin))
            {
                string aranan = metin.Trim();
                sonuc = Notlar.Where(n =>
                    n.Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    n.Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase));
            }

            return sonuc.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
        }

        // Bir notu düz metin (.txt) dosyası olarak dışa aktarır
        public static void TxtOlarakDisaAktar(Not not, string hedefYol)
        {
            using StreamWriter yazici = new StreamWriter(hedefYol, false, Encoding.UTF8);
            yazici.WriteLine(not.Baslik);
            yazici.WriteLine(new string('-', Math.Max(not.Baslik.Length, 10)));
            yazici.WriteLine($"Oluşturma : {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
            yazici.WriteLine($"Düzenleme : {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
            yazici.WriteLine();
            yazici.WriteLine(not.Icerik);
        }
    }
}