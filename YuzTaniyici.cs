using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    // Bir tahminin sonucunu tutar
    public class TahminSonucu
    {
        public string Etiket { get; init; } = "";
        public double Mesafe { get; init; }      // LBPH mesafesi: küçük = daha benzer
        public bool Taninmadi { get; init; }
        public int GuvenYuzdesi => (int)Math.Clamp(100 - Mesafe, 0, 100);
    }

    // LBPH algoritması ile yüz tanıma modeli
    public class YuzTaniyici : IDisposable
    {
        public const int YuzBoyutu = 200;        // tüm yüzler 200x200'e getirilir
        public const double TanimaEsigi = 80;    // bu mesafenin üstü "Bilinmiyor"

        private LBPHFaceRecognizer? model;
        private List<string> etiketAdlari = new();

        public bool EgitildiMi => model != null;

        // Gri görüntüden yüz bölgesini kesip standart boyuta getirir
        public static Mat YuzuHazirla(Mat gri, Rect bolge)
        {
            using var kesit = new Mat(gri, bolge);
            var hazir = new Mat();
            Cv2.Resize(kesit, hazir, new OpenCvSharp.Size(YuzBoyutu, YuzBoyutu));
            return hazir;
        }

        public void Egit(Dictionary<string, List<Mat>> ornekler)
        {
            if (ornekler.Count < 2)
                throw new InvalidOperationException("Eğitim için en az 2 farklı etiket gerekli.");

            var resimler = new List<Mat>();
            var numaralar = new List<int>();
            var adlar = new List<string>();
            int no = 0;
            foreach (var cift in ornekler)
            {
                adlar.Add(cift.Key);
                foreach (Mat resim in cift.Value)
                {
                    resimler.Add(resim);
                    numaralar.Add(no);
                }
                no++;
            }

            model?.Dispose();
            model = LBPHFaceRecognizer.Create();
            model.Train(resimler, numaralar);
            etiketAdlari = adlar;
        }

        public TahminSonucu Tahmin(Mat yuz)
        {
            if (model == null)
                throw new InvalidOperationException("Model henüz eğitilmedi.");

            model.Predict(yuz, out int no, out double mesafe);
            bool taninmadi = mesafe > TanimaEsigi || no < 0 || no >= etiketAdlari.Count;

            return new TahminSonucu
            {
                Etiket = taninmadi ? "Bilinmiyor" : etiketAdlari[no],
                Mesafe = mesafe,
                Taninmadi = taninmadi
            };
        }

        public void Sifirla()
        {
            model?.Dispose();
            model = null;
            etiketAdlari.Clear();
        }

        public void Dispose() => model?.Dispose();
    }
}