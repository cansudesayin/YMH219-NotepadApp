namespace NotepadApp
{
    public partial class Form1 : Form
    {
        // Notlar kullanıcının AppData klasöründe JSON olarak saklanır
        private readonly NotDeposu depo = new NotDeposu(
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                         "YMH219-NotepadApp", "notlar.json"));

        private Not? seciliNot;            // listede seçili olan (düzenlenen) not; null ise yeni not
        private bool listeGuncelleniyor;   // liste yenilenirken seçim olayını yok saymak için

        // Arayüz kontrolleri
        private readonly MenuStrip menu = new MenuStrip();
        private readonly SplitContainer bolme = new SplitContainer();
        private readonly TextBox txtAra = new TextBox();
        private readonly ListBox lstNotlar = new ListBox();
        private readonly TextBox txtBaslik = new TextBox();
        private readonly TextBox txtIcerik = new TextBox();
        private readonly Label lblTarih = new Label();
        private readonly Button btnYeni = new Button();
        private readonly Button btnKaydet = new Button();
        private readonly Button btnSil = new Button();
        private readonly Button btnDisaAktar = new Button();
        private readonly StatusStrip durumCubugu = new StatusStrip();
        private readonly ToolStripStatusLabel lblDurum = new ToolStripStatusLabel();

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            Load += Form1_Load;
        }

        // Tüm kontrolleri kodla oluşturup yerleştirir
        private void ArayuzuOlustur()
        {
            Text = "Not Defteri - YMH219";
            ClientSize = new Size(1000, 620);
            MinimumSize = new Size(750, 450);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            // ----- Menü -----
            ToolStripMenuItem dosyaMenu = new ToolStripMenuItem("Dosya");
            ToolStripMenuItem miYeni = new ToolStripMenuItem("Yeni Not", null, BtnYeni_Click);
            ToolStripMenuItem miKaydet = new ToolStripMenuItem("Kaydet", null, BtnKaydet_Click)
            {
                ShortcutKeys = Keys.Control | Keys.S
            };
            ToolStripMenuItem miDisaAktar = new ToolStripMenuItem("Seçili notu TXT olarak dışa aktar...", null, BtnDisaAktar_Click);
            ToolStripMenuItem miYenidenYukle = new ToolStripMenuItem("Notları dosyadan yeniden yükle", null, MiYenidenYukle_Click);
            ToolStripMenuItem miCikis = new ToolStripMenuItem("Çıkış", null, (s, e) => Close());
            dosyaMenu.DropDownItems.AddRange(new ToolStripItem[]
            {
                miYeni, miKaydet, miDisaAktar, new ToolStripSeparator(), miYenidenYukle, new ToolStripSeparator(), miCikis
            });

            ToolStripMenuItem yardimMenu = new ToolStripMenuItem("Yardım");
            ToolStripMenuItem miDosyaYeri = new ToolStripMenuItem("Kayıt dosyasının yeri", null, MiDosyaYeri_Click);
            yardimMenu.DropDownItems.Add(miDosyaYeri);

            menu.Items.AddRange(new ToolStripItem[] { dosyaMenu, yardimMenu });
            MainMenuStrip = menu;

            // ----- Sol taraf: arama kutusu ve not listesi -----
            txtAra.Dock = DockStyle.Fill;
            txtAra.PlaceholderText = "Başlık veya içerikte ara...";
            txtAra.TextChanged += TxtAra_TextChanged;

            lstNotlar.Dock = DockStyle.Fill;
            lstNotlar.IntegralHeight = false;
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

            TableLayoutPanel sol = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(8)
            };
            sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // arama kutusu
            sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));     // liste
            sol.Controls.Add(txtAra, 0, 0);
            sol.Controls.Add(lstNotlar, 0, 1);

            // ----- Sağ taraf: başlık, içerik, tarih bilgisi ve butonlar -----
            txtBaslik.Dock = DockStyle.Fill;
            txtBaslik.PlaceholderText = "Not başlığı";

            txtIcerik.Dock = DockStyle.Fill;
            txtIcerik.Multiline = true;
            txtIcerik.AcceptsReturn = true;
            txtIcerik.ScrollBars = ScrollBars.Vertical;
            txtIcerik.PlaceholderText = "Notunuzu buraya yazın...";

            lblTarih.AutoSize = true;
            lblTarih.ForeColor = Color.DimGray;
            lblTarih.Margin = new Padding(3, 6, 3, 6);

            btnYeni.Text = "Yeni Not";
            btnYeni.AutoSize = true;
            btnYeni.Click += BtnYeni_Click;

            btnKaydet.Text = "Kaydet";
            btnKaydet.AutoSize = true;
            btnKaydet.Click += BtnKaydet_Click;

            btnSil.Text = "Sil";
            btnSil.AutoSize = true;
            btnSil.Click += BtnSil_Click;

            btnDisaAktar.Text = "TXT Dışa Aktar";
            btnDisaAktar.AutoSize = true;
            btnDisaAktar.Click += BtnDisaAktar_Click;

            FlowLayoutPanel butonlar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            butonlar.Controls.AddRange(new Control[] { btnYeni, btnKaydet, btnSil, btnDisaAktar });

            TableLayoutPanel sag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(8)
            };
            sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // "Başlık" etiketi
            sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // başlık kutusu
            sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // "İçerik" etiketi
            sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));     // içerik kutusu (kalan alan)
            sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // tarih bilgisi
            sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // butonlar

            sag.Controls.Add(new Label { Text = "Başlık", AutoSize = true }, 0, 0);
            sag.Controls.Add(txtBaslik, 0, 1);
            sag.Controls.Add(new Label { Text = "İçerik", AutoSize = true, Margin = new Padding(3, 10, 3, 3) }, 0, 2);
            sag.Controls.Add(txtIcerik, 0, 3);
            sag.Controls.Add(lblTarih, 0, 4);
            sag.Controls.Add(butonlar, 0, 5);

            bolme.Dock = DockStyle.Fill;
            bolme.Panel1.Controls.Add(sol);
            bolme.Panel2.Controls.Add(sag);

            lblDurum.Text = "Hazır";
            durumCubugu.Items.Add(lblDurum);

            // Sıra önemli: önce alanı dolduracak bölme, sonra alttaki durum çubuğu, en son üstteki menü
            Controls.Add(bolme);
            Controls.Add(durumCubugu);
            Controls.Add(menu);
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            bolme.SplitterDistance = 360;      // form boyutu belli olduktan sonra ayarlanmalı
            Durum(depo.Yukle());               // açılışta notları otomatik yükle
            ListeyiYenile();
            FormuDoldur(null);
        }

        // Listeyi arama kutusuna göre filtrelenmiş notlarla yeniden doldurur
        private void ListeyiYenile()
        {
            listeGuncelleniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();

            foreach (Not not in depo.Ara(txtAra.Text))
                lstNotlar.Items.Add(not);

            if (seciliNot != null && lstNotlar.Items.Contains(seciliNot))
                lstNotlar.SelectedItem = seciliNot;

            lstNotlar.EndUpdate();
            listeGuncelleniyor = false;

            Text = $"Not Defteri - YMH219  ({depo.Notlar.Count} not)";
        }

        // Seçili notu sağdaki kutulara yazar; null ise kutuları temizler
        private void FormuDoldur(Not? not)
        {
            if (not == null)
            {
                txtBaslik.Clear();
                txtIcerik.Clear();
                lblTarih.Text = "Yeni not (henüz kaydedilmedi)";
            }
            else
            {
                txtBaslik.Text = not.Baslik;
                txtIcerik.Text = not.Icerik;
                lblTarih.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}    |    " +
                                $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            }
        }

        private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listeGuncelleniyor) return;

            if (lstNotlar.SelectedItem is Not not)
            {
                seciliNot = not;
                FormuDoldur(not);
            }
        }

        private void TxtAra_TextChanged(object? sender, EventArgs e)
        {
            ListeyiYenile();

            if (string.IsNullOrWhiteSpace(txtAra.Text))
                Durum("Tüm notlar listeleniyor.");
            else
                Durum($"\"{txtAra.Text.Trim()}\" için {lstNotlar.Items.Count} not bulundu.");
        }

        private void BtnYeni_Click(object? sender, EventArgs e)
        {
            seciliNot = null;
            lstNotlar.ClearSelected();
            FormuDoldur(null);
            txtBaslik.Focus();
            Durum("Yeni bir not yazabilirsiniz.");
        }

        // Yeni notu ekler ya da seçili notu günceller, ardından dosyaya kaydeder
        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            if (baslik == "")
            {
                MessageBox.Show("Lütfen bir başlık girin.", "Eksik bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            bool yeniMi = seciliNot == null;
            Not not;
            if (seciliNot == null)
            {
                not = new Not();
                depo.Ekle(not);
            }
            else
            {
                not = seciliNot;
                not.DuzenlemeTarihi = DateTime.Now;
            }

            not.Baslik = baslik;
            not.Icerik = txtIcerik.Text;
            seciliNot = not;

            if (DiskeKaydet())
                Durum(yeniMi ? "Yeni not eklendi ve kaydedildi." : "Not güncellendi ve kaydedildi.");

            ListeyiYenile();
            FormuDoldur(not);
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Not seçilmedi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult cevap = MessageBox.Show($"\"{seciliNot.Baslik}\" silinsin mi?", "Silme onayı",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            depo.Sil(seciliNot);
            seciliNot = null;

            if (DiskeKaydet())
                Durum("Not silindi.");

            ListeyiYenile();
            FormuDoldur(null);
        }

        // Seçili notu kullanıcının seçtiği konuma .txt olarak kaydeder
        private void BtnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Dışa aktarmak için önce listeden bir not seçin.", "Not seçilmedi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog pencere = new SaveFileDialog
            {
                Title = "Notu TXT olarak dışa aktar",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = GuvenliDosyaAdi(seciliNot.Baslik) + ".txt"
            };

            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                NotDeposu.TxtOlarakDisaAktar(seciliNot, pencere.FileName);
                Durum($"Not dışa aktarıldı: {pencere.FileName}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Dışa aktarma hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Durum("Dışa aktarma başarısız!");
            }
        }

        private void MiYenidenYukle_Click(object? sender, EventArgs e)
        {
            seciliNot = null;
            Durum(depo.Yukle());
            ListeyiYenile();
            FormuDoldur(null);
        }

        private void MiDosyaYeri_Click(object? sender, EventArgs e)
        {
            MessageBox.Show($"Notlar şu dosyada saklanıyor:\n\n{depo.DosyaYolu}", "Kayıt dosyası",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Kaydetme sırasında hata olursa programı çökertmeden kullanıcıya bildirir
        private bool DiskeKaydet()
        {
            try
            {
                depo.Kaydet();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"Notlar kaydedilemedi:\n{ex.Message}", "Kayıt hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Durum("Kayıt başarısız!");
                return false;
            }
        }

        // Dosya adında kullanılamayan karakterleri (\ / : * ? " < > |) alt çizgiyle değiştirir
        private static string GuvenliDosyaAdi(string ad)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            return ad;
        }

        private void Durum(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}