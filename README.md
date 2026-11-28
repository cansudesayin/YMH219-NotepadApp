# YMH219 - Not Defteri Uygulaması

Notları bilgisayarda kalıcı olarak saklayan, Windows Forms ile geliştirilmiş bir masaüstü not defteri uygulaması. Notlar JSON biçiminde bir dosyaya serileştirilir ve uygulama her açıldığında otomatik olarak geri yüklenir. Uygulama kapatılıp açılsa bile notlar korunur.

Bu proje **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (Windows Forms)
- **Geliştirme ortamı:** Visual Studio Community 2026
- **Dosya işlemleri:** `System.IO` (`File`, `Directory`, `Path`, `StreamWriter`)
- **Serileştirme:** `System.Text.Json` (.NET ile birlikte gelir)
- **NuGet paketleri:** Ek bir NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows, Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü ile) ya da .NET 10 SDK.

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/cansudesayin/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.slnx` dosyasını Visual Studio ile açın.
3. **F5** (ya da **Ctrl+F5**) ile çalıştırın.

Visual Studio olmadan, komut satırından da çalıştırılabilir:

```bash
cd YMH219-NotepadApp
dotnet run --project NotepadApp
```

## Temel Özellikler

- **Not ekleme, listeleme, düzenleme ve silme:** Her not bir başlık ve içerikten oluşur. Silme işleminden önce onay istenir.
- **Kalıcı kayıt (JSON serileştirme):** Notlar her işlemden sonra otomatik olarak `notlar.json` dosyasına kaydedilir ve uygulama açılırken otomatik yüklenir.
- **Tarih bilgisi:** Her notun oluşturma ve son düzenleme tarihi tutulur ve gösterilir. Liste en son düzenlenen not en üstte olacak şekilde sıralanır.
- **TXT olarak dışa aktarma:** Seçili not, başlığı ve tarih bilgileriyle birlikte düz metin (.txt) dosyası olarak kaydedilebilir.
- **Arama:** Başlıkta veya içerikte büyük/küçük harf duyarsız arama yapılabilir.
- **Hata yönetimi:**
  - Kayıt dosyası yoksa yeni bir not defteri başlatılır.
  - Kayıt dosyası bozuksa uygulama çökmez; bozuk dosyanın yedeği (`notlar.json.bozuk`) alınır ve boş bir listeyle devam edilir.
  - Kaydetme veya dışa aktarma sırasında oluşan dosya hataları kullanıcıya mesaj kutusuyla bildirilir.
- **Kullanıcı geri bildirimi:** Alt kısımdaki durum çubuğu her işlemin sonucunu gösterir (ör. "Not güncellendi ve kaydedildi.").
- **Menü ve kısayol:** Dosya menüsünden yeni not, kaydetme (**Ctrl+S**), dışa aktarma ve yeniden yükleme yapılabilir. Yardım menüsünden kayıt dosyasının konumu görülebilir.

## Ekran Görüntüleri

**Not listesi ve seçili notun düzenlenmesi**

![Not listesi ve düzenleme ekranı](ekran-goruntuleri/ekran1.png)

**Arama, menü ve TXT dışa aktarma butonu**

![Arama yapılmış ekran](ekran-goruntuleri/ekran2.png)

## Proje Yapısı

```
YMH219-NotepadApp/
├── NotepadApp/
│   ├── Not.cs            # Tek bir notu temsil eden sınıf (başlık, içerik, tarihler)
│   ├── NotDeposu.cs      # List<Not> yönetimi, JSON kaydet/yükle, arama, TXT dışa aktarma
│   ├── Form1.cs          # Arayüz ve olaylar (ekle, düzenle, sil, ara, dışa aktar)
│   ├── Form1.Designer.cs
│   └── Program.cs        # Uygulamanın giriş noktası
├── ekran-goruntuleri/
├── .gitignore
├── README.md
└── YMH219-NotepadApp.slnx
```

Notların saklandığı dosya: `%APPDATA%\YMH219-NotepadApp\notlar.json`

## Bilinen Sınırlamalar ve Geliştirme Notları

- Bir not düzenlenip **Kaydet**'e basılmadan başka bir nota geçilirse yapılan değişiklikler kaydedilmez; kullanıcı uyarılmaz.
- İçerik düz metindir; kalın, italik gibi biçimlendirme (RichTextBox) desteklenmez.
- Kategori veya etiket desteği yoktur.
- Uygulama Windows Forms kullandığı için yalnızca Windows'ta çalışır.
- İleride eklenebilecekler: kaydedilmemiş değişiklik uyarısı, kategori/etiket, zengin metin biçimlendirme, birden fazla notu toplu dışa aktarma.

## Öğrenci Bilgileri

- **Ad Soyad:** Cansude Sayın
- **Öğrenci No:** 250541096
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
