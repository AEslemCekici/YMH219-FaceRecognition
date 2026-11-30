using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Örnek yüzleri Ornekler/<Etiket>/ klasörlerinde saklar ve yükler
    public class OrnekDeposu
    {
        public string AnaKlasor { get; }

        public OrnekDeposu(string anaKlasor)
        {
            AnaKlasor = anaKlasor;
            Directory.CreateDirectory(AnaKlasor);
        }

        // Etiketi klasör adı olarak güvenli hale getirir (Türkçe karakter ve boşluk yok)
        public static string EtiketiTemizle(string etiket)
        {
            string sonuc = etiket.Trim()
                .Replace('ç', 'c').Replace('Ç', 'C').Replace('ğ', 'g').Replace('Ğ', 'G')
                .Replace('ı', 'i').Replace('İ', 'I').Replace('ö', 'o').Replace('Ö', 'O')
                .Replace('ş', 's').Replace('Ş', 'S').Replace('ü', 'u').Replace('Ü', 'U')
                .Replace(' ', '_');
            return new string(sonuc.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
        }

        public void Kaydet(string etiket, Mat yuz)
        {
            string klasor = Path.Combine(AnaKlasor, etiket);
            Directory.CreateDirectory(klasor);
            string yol = Path.Combine(klasor, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
            Cv2.ImEncode(".png", yuz, out byte[] veri);
            File.WriteAllBytes(yol, veri);
        }

        public Dictionary<string, int> OrnekSayilari()
        {
            var sonuc = new Dictionary<string, int>();
            foreach (string klasor in Directory.GetDirectories(AnaKlasor))
            {
                int adet = Directory.GetFiles(klasor, "*.png").Length;
                if (adet > 0) sonuc[Path.GetFileName(klasor)] = adet;
            }
            return sonuc;
        }

        public Dictionary<string, List<Mat>> TumOrnekleriYukle()
        {
            var sonuc = new Dictionary<string, List<Mat>>();
            foreach (string klasor in Directory.GetDirectories(AnaKlasor))
            {
                var liste = new List<Mat>();
                foreach (string dosya in Directory.GetFiles(klasor, "*.png"))
                {
                    Mat resim = Cv2.ImDecode(File.ReadAllBytes(dosya), ImreadModes.Grayscale);
                    if (!resim.Empty()) liste.Add(resim);
                    else resim.Dispose();
                }
                if (liste.Count > 0) sonuc[Path.GetFileName(klasor)] = liste;
            }
            return sonuc;
        }

        public void EtiketiSil(string etiket)
        {
            string klasor = Path.Combine(AnaKlasor, etiket);
            if (Directory.Exists(klasor)) Directory.Delete(klasor, true);
        }
    }
}