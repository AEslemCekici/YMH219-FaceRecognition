using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        // Durum renkleri
        private static readonly Color RenkBilgi = Color.SteelBlue;
        private static readonly Color RenkBasari = Color.SeaGreen;
        private static readonly Color RenkUyari = Color.DarkOrange;
        private static readonly Color RenkHata = Color.Firebrick;

        // Arayüz kontrolleri (kodla oluşturulur)
        private readonly Label lblBaslik = new();
        private readonly PictureBox picGoruntu = new();
        private readonly Label lblDurum = new();
        private readonly Button btnKameraBaslat = new();
        private readonly Button btnKameraDurdur = new();
        private readonly Button btnGorselSec = new();
        private readonly TextBox txtEtiket = new();
        private readonly Button btnYuzKaydet = new();
        private readonly ListBox lstEtiketler = new();
        private readonly Button btnEtiketSil = new();
        private readonly Button btnModelEgit = new();
        private readonly Label lblTahmin = new();
        private readonly Label lblGuven = new();
        private readonly ProgressBar pbGuven = new();
        private readonly Label lblYuzSayisi = new();
        private readonly System.Windows.Forms.Timer tmrKamera = new();

        // OpenCV ve uygulama nesneleri
        private YuzAlgilayici? algilayici;
        private readonly YuzTaniyici taniyici = new();
        private readonly OrnekDeposu depo;
        private VideoCapture? kamera;
        private Mat? sonKare;            // ekrandaki son ham görüntü
        private int kaydedilecekAdet;    // kamerada art arda kaydedilecek örnek sayısı
        private int kareSayaci;

        public Form1()
        {
            InitializeComponent();
            depo = new OrnekDeposu(Path.Combine(AppContext.BaseDirectory, "Ornekler"));
            ArayuzuKur();

            btnKameraBaslat.Click += BtnKameraBaslat_Click;
            btnKameraDurdur.Click += BtnKameraDurdur_Click;
            btnGorselSec.Click += BtnGorselSec_Click;
            btnYuzKaydet.Click += BtnYuzKaydet_Click;
            btnEtiketSil.Click += BtnEtiketSil_Click;
            btnModelEgit.Click += (s, e) => ModeliEgit(sessiz: false);
            tmrKamera.Interval = 40;
            tmrKamera.Tick += TmrKamera_Tick;
            FormClosing += Form1_FormClosing;

            ModeliYukle();
            EtiketListesiniYenile();
            if (depo.OrnekSayilari().Count >= 2) ModeliEgit(sessiz: true);
            TahminiGoster(0, null);
            ButonlariGuncelle();
        }

        // ---------------- ARAYÜZ ----------------
        private void ArayuzuKur()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Yüz Algılama ve Tanıma - OpenCV";
            ClientSize = new System.Drawing.Size(1010, 562);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(244, 246, 250);
            Font = new Font("Segoe UI", 9.75f);

            lblBaslik.Text = "Yüz Algılama ve Tanıma (OpenCV)";
            lblBaslik.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 60, 110);
            lblBaslik.SetBounds(12, 8, 640, 34);

            picGoruntu.SetBounds(12, 48, 640, 480);
            picGoruntu.BackColor = Color.FromArgb(30, 30, 36);
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.BorderStyle = BorderStyle.FixedSingle;

            lblDurum.SetBounds(12, 534, 640, 24);
            lblDurum.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);

            // 1) Görüntü kaynağı
            var grpKaynak = new GroupBox { Text = "1) Görüntü Kaynağı" };
            grpKaynak.SetBounds(670, 48, 326, 112);
            ButonStili(btnKameraBaslat, "Kamera Başlat", Color.FromArgb(46, 139, 87));
            btnKameraBaslat.SetBounds(12, 26, 146, 34);
            ButonStili(btnKameraDurdur, "Kamera Durdur", Color.FromArgb(178, 34, 34));
            btnKameraDurdur.SetBounds(168, 26, 146, 34);
            ButonStili(btnGorselSec, "Görsel Seç (Dosyadan)", Color.FromArgb(70, 110, 180));
            btnGorselSec.SetBounds(12, 68, 302, 34);
            grpKaynak.Controls.AddRange(new Control[] { btnKameraBaslat, btnKameraDurdur, btnGorselSec });

            // 2) Örnek toplama
            var grpOrnek = new GroupBox { Text = "2) Örnek Yüz Toplama" };
            grpOrnek.SetBounds(670, 168, 326, 192);
            var lblEtiket = new Label { Text = "Etiket adı:" };
            lblEtiket.SetBounds(12, 28, 76, 22);
            txtEtiket.SetBounds(90, 25, 224, 26);
            txtEtiket.PlaceholderText = "ör. Eslem";
            ButonStili(btnYuzKaydet, "Yüz Kaydet", Color.FromArgb(218, 130, 30));
            btnYuzKaydet.SetBounds(12, 58, 302, 32);
            lstEtiketler.SetBounds(12, 98, 210, 84);
            ButonStili(btnEtiketSil, "Sil", Color.FromArgb(120, 120, 130));
            btnEtiketSil.SetBounds(230, 98, 84, 32);
            grpOrnek.Controls.AddRange(new Control[] { lblEtiket, txtEtiket, btnYuzKaydet, lstEtiketler, btnEtiketSil });

            // 3) Tanıma
            var grpTanima = new GroupBox { Text = "3) Tanıma Sonucu" };
            grpTanima.SetBounds(670, 368, 326, 160);
            ButonStili(btnModelEgit, "Modeli Eğit", Color.FromArgb(100, 70, 160));
            btnModelEgit.SetBounds(12, 26, 302, 34);
            lblTahmin.SetBounds(12, 66, 302, 36);
            lblTahmin.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblTahmin.TextAlign = ContentAlignment.MiddleCenter;
            lblTahmin.BackColor = Color.White;
            lblTahmin.BorderStyle = BorderStyle.FixedSingle;
            lblGuven.SetBounds(12, 106, 302, 22);
            pbGuven.SetBounds(12, 130, 302, 18);
            grpTanima.Controls.AddRange(new Control[] { btnModelEgit, lblTahmin, lblGuven, pbGuven });

            lblYuzSayisi.SetBounds(670, 534, 326, 24);
            lblYuzSayisi.Text = "Algılanan yüz: 0";

            Controls.AddRange(new Control[] { lblBaslik, picGoruntu, lblDurum, grpKaynak, grpOrnek, grpTanima, lblYuzSayisi });
            ResumeLayout(true);
        }

        private static void ButonStili(Button buton, string metin, Color renk)
        {
            buton.Text = metin;
            buton.BackColor = renk;
            buton.ForeColor = Color.White;
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
            buton.Cursor = Cursors.Hand;
        }

        private void DurumGoster(string mesaj, Color renk)
        {
            lblDurum.Text = "● " + mesaj;
            lblDurum.ForeColor = renk;
        }

        private void ButonlariGuncelle()
        {
            bool kameraAcik = kamera != null;
            bool modelVar = algilayici != null;
            btnKameraBaslat.Enabled = modelVar && !kameraAcik;
            btnKameraDurdur.Enabled = kameraAcik;
            btnGorselSec.Enabled = modelVar && !kameraAcik;
            btnYuzKaydet.Enabled = modelVar && sonKare != null;
        }

        private void EtiketListesiniYenile()
        {
            lstEtiketler.Items.Clear();
            foreach (var cift in depo.OrnekSayilari())
                lstEtiketler.Items.Add($"{cift.Key}  ({cift.Value} örnek)");
        }

        private void TahminiGoster(int yuzSayisi, TahminSonucu? sonuc)
        {
            lblYuzSayisi.Text = $"Algılanan yüz: {yuzSayisi}";
            if (yuzSayisi == 0)
            {
                lblTahmin.Text = "Yüz yok";
                lblTahmin.ForeColor = Color.Gray;
                lblGuven.Text = "Güven: -";
                pbGuven.Value = 0;
            }
            else if (sonuc == null)
            {
                lblTahmin.Text = "Model eğitilmedi";
                lblTahmin.ForeColor = RenkUyari;
                lblGuven.Text = "En az 2 etiket kaydedip modeli eğitin.";
                pbGuven.Value = 0;
            }
            else
            {
                lblTahmin.Text = sonuc.Etiket;
                lblTahmin.ForeColor = sonuc.Taninmadi ? RenkHata : RenkBasari;
                lblGuven.Text = $"Güven: %{sonuc.GuvenYuzdesi}  (mesafe {sonuc.Mesafe:F1}, eşik {YuzTaniyici.TanimaEsigi})";
                pbGuven.Value = sonuc.GuvenYuzdesi;
            }
        }

        // ---------------- MODEL ----------------
        private void ModeliYukle()
        {
            string yol = Path.Combine(AppContext.BaseDirectory, "Modeller", "haarcascade_frontalface_default.xml");
            try
            {
                algilayici = new YuzAlgilayici(yol);
                DurumGoster("Hazır. Kamerayı başlatın veya bir görsel seçin.", RenkBilgi);
            }
            catch (Exception ex)
            {
                algilayici = null;
                DurumGoster("Yüz algılama modeli yüklenemedi!", RenkHata);
                MessageBox.Show(ex.Message + "\n\nModeller klasöründeki xml dosyasının 'Çıkış Dizinine Kopyala' ayarı 'Her zaman kopyala' olmalı.",
                    "Model Dosyası Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ModeliEgit(bool sessiz)
        {
            Dictionary<string, List<Mat>> ornekler = depo.TumOrnekleriYukle();
            try
            {
                if (ornekler.Count < 2)
                {
                    if (!sessiz)
                        MessageBox.Show($"Eğitim için en az 2 farklı etiket gerekli. Şu an: {ornekler.Count}\n\nEtiket adı yazıp 'Yüz Kaydet' ile örnek toplayın.",
                            "Yetersiz Örnek", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Cursor = Cursors.WaitCursor;
                taniyici.Egit(ornekler);
                int toplam = ornekler.Values.Sum(l => l.Count);
                DurumGoster($"Model eğitildi: {ornekler.Count} etiket, {toplam} örnek.", RenkBasari);

                // Kamera kapalıysa ekrandaki görseli yeni modelle tekrar değerlendir
                if (sonKare != null && kamera == null) KareyiIsle(sonKare.Clone());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model eğitilemedi:\n" + ex.Message, "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                foreach (var liste in ornekler.Values)
                    foreach (Mat m in liste) m.Dispose();
            }
        }

        // ---------------- GÖRÜNTÜ İŞLEME ----------------
        // Yüzleri bulur, tanır, dikdörtgen + etiket çizer ve ekranda gösterir
        private void KareyiIsle(Mat ham)
        {
            if (algilayici == null) { ham.Dispose(); return; }
            sonKare?.Dispose();
            sonKare = ham;

            using Mat gri = YuzAlgilayici.GriYap(ham);
            Rect[] yuzler = algilayici.YuzleriBul(gri);
            using Mat cizim = ham.Clone();

            TahminSonucu? enBuyukSonuc = null;
            int enBuyukAlan = 0;

            foreach (Rect yuz in yuzler)
            {
                Scalar renk = new Scalar(0, 190, 255);   // turuncu: model eğitilmedi
                string yazi = "Yuz";

                if (taniyici.EgitildiMi)
                {
                    using Mat hazir = YuzTaniyici.YuzuHazirla(gri, yuz);
                    TahminSonucu sonuc = taniyici.Tahmin(hazir);
                    renk = sonuc.Taninmadi ? new Scalar(60, 60, 220) : new Scalar(80, 190, 80);
                    yazi = $"{sonuc.Etiket} %{sonuc.GuvenYuzdesi}";
                    if (yuz.Width * yuz.Height > enBuyukAlan)
                    {
                        enBuyukAlan = yuz.Width * yuz.Height;
                        enBuyukSonuc = sonuc;
                    }
                }

                int ustY = Math.Max(yuz.Y - 32, 0);
                Cv2.Rectangle(cizim, yuz, renk, 3);
                Cv2.Rectangle(cizim, new Rect(yuz.X, ustY, yuz.Width, 32), renk, -1);
                Cv2.PutText(cizim, yazi, new OpenCvSharp.Point(yuz.X + 6, ustY + 23),
                    HersheyFonts.HersheySimplex, 0.7, Scalar.White, 2);
            }

            Image? eskiResim = picGoruntu.Image;
            picGoruntu.Image = BitmapConverter.ToBitmap(cizim);
            eskiResim?.Dispose();

            TahminiGoster(yuzler.Length, enBuyukSonuc);
            ButonlariGuncelle();
        }

        // ---------------- KAMERA ----------------
        private void BtnKameraBaslat_Click(object? sender, EventArgs e)
        {
            DurumGoster("Kamera açılıyor...", RenkBilgi);
            Refresh();
            Cursor = Cursors.WaitCursor;
            try
            {
                kamera = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
                if (!kamera.IsOpened())
                {
                    kamera.Dispose();
                    kamera = null;
                    DurumGoster("Kamera bulunamadı.", RenkHata);
                    MessageBox.Show("Kamera bulunamadı veya başka bir uygulama tarafından kullanılıyor.\n\nKamera yoksa 'Görsel Seç' ile dosyadan resim kullanabilirsiniz.",
                        "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    tmrKamera.Start();
                    DurumGoster("Kamera açık - canlı görüntü işleniyor.", RenkUyari);
                }
            }
            catch (Exception ex)
            {
                kamera = null;
                DurumGoster("Kamera başlatılamadı.", RenkHata);
                MessageBox.Show("Kamera başlatılırken hata oluştu:\n" + ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                ButonlariGuncelle();
            }
        }

        private void KamerayiDurdur()
        {
            tmrKamera.Stop();
            kaydedilecekAdet = 0;
            if (kamera != null)
            {
                kamera.Release();
                kamera.Dispose();
                kamera = null;
            }
        }

        private void BtnKameraDurdur_Click(object? sender, EventArgs e)
        {
            KamerayiDurdur();
            DurumGoster("Kamera durduruldu. Son kare ekranda duruyor.", RenkBilgi);
            ButonlariGuncelle();
        }

        private void TmrKamera_Tick(object? sender, EventArgs e)
        {
            if (kamera == null) return;
            var kare = new Mat();
            if (!kamera.Read(kare) || kare.Empty())
            {
                kare.Dispose();
                return;
            }
            Cv2.Flip(kare, kare, FlipMode.Y);   // ayna görüntüsü
            kareSayaci++;
            KareyiIsle(kare);

            // "Yüz Kaydet" basıldıysa birkaç karede bir örnek kaydet
            if (kaydedilecekAdet > 0 && kareSayaci % 4 == 0 && sonKare != null)
            {
                if (OrnekKaydet(sonKare, sessiz: true))
                {
                    kaydedilecekAdet--;
                    if (kaydedilecekAdet == 0)
                        DurumGoster("Örnekler kaydedildi. Şimdi 'Modeli Eğit'e basın.", RenkBasari);
                }
            }
        }

        // ---------------- DOSYADAN GÖRSEL ----------------
        private void BtnGorselSec_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Yüz içeren bir görsel seçin",
                Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                Mat resim = Cv2.ImDecode(File.ReadAllBytes(dlg.FileName), ImreadModes.Color);
                if (resim.Empty())
                {
                    resim.Dispose();
                    MessageBox.Show("Seçilen dosya okunamadı. Geçerli bir resim seçin.", "Görsel Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (resim.Width > 1000)   // büyük telefon fotoğraflarını küçült
                {
                    double oran = 1000.0 / resim.Width;
                    var kucuk = new Mat();
                    Cv2.Resize(resim, kucuk, new OpenCvSharp.Size(), oran, oran);
                    resim.Dispose();
                    resim = kucuk;
                }
                KareyiIsle(resim);
                DurumGoster("Görsel yüklendi: " + Path.GetFileName(dlg.FileName), RenkBasari);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görsel açılırken hata oluştu:\n" + ex.Message, "Görsel Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- ÖRNEK KAYDETME ----------------
        private void BtnYuzKaydet_Click(object? sender, EventArgs e)
        {
            string etiket = OrnekDeposu.EtiketiTemizle(txtEtiket.Text);
            if (etiket.Length == 0)
            {
                MessageBox.Show("Önce bir etiket adı yazın (ör. Eslem).", "Etiket Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEtiket.Focus();
                return;
            }
            txtEtiket.Text = etiket;

            if (kamera != null)
            {
                kaydedilecekAdet = 10;
                DurumGoster($"'{etiket}' için 10 örnek kaydediliyor... Başınızı hafifçe oynatın.", RenkUyari);
            }
            else if (sonKare != null && OrnekKaydet(sonKare, sessiz: false))
            {
                DurumGoster($"'{etiket}' için örnek kaydedildi. Farklı görsellerle tekrarlayın.", RenkBasari);
            }
        }

        private bool OrnekKaydet(Mat kare, bool sessiz)
        {
            if (algilayici == null) return false;
            string etiket = OrnekDeposu.EtiketiTemizle(txtEtiket.Text);
            if (etiket.Length == 0) return false;

            using Mat gri = YuzAlgilayici.GriYap(kare);
            Rect[] yuzler = algilayici.YuzleriBul(gri);
            if (yuzler.Length != 1)
            {
                if (!sessiz)
                    MessageBox.Show(yuzler.Length == 0
                        ? "Görüntüde yüz bulunamadı."
                        : "Görüntüde birden fazla yüz var. Örnek kaydı için tek yüz olmalı.",
                        "Örnek Kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                using Mat hazir = YuzTaniyici.YuzuHazirla(gri, yuzler[0]);
                depo.Kaydet(etiket, hazir);
                EtiketListesiniYenile();
                return true;
            }
            catch (Exception ex)
            {
                kaydedilecekAdet = 0;
                MessageBox.Show("Örnek kaydedilemedi:\n" + ex.Message, "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void BtnEtiketSil_Click(object? sender, EventArgs e)
        {
            if (lstEtiketler.SelectedItem is not string secili)
            {
                MessageBox.Show("Silmek için listeden bir etiket seçin.", "Etiket Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string etiket = secili.Split("  (")[0];
            if (MessageBox.Show($"'{etiket}' etiketine ait tüm örnekler silinsin mi?", "Silme Onayı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                depo.EtiketiSil(etiket);
                EtiketListesiniYenile();
                taniyici.Sifirla();
                ModeliEgit(sessiz: true);
                DurumGoster($"'{etiket}' silindi.", RenkBilgi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silinemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- KAPANIŞ ----------------
        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            KamerayiDurdur();
            algilayici?.Dispose();
            taniyici.Dispose();
            sonKare?.Dispose();
        }
    }
}