using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Haar cascade modeli ile görüntüdeki yüz bölgelerini bulur
    public class YuzAlgilayici : IDisposable
    {
        private readonly CascadeClassifier siniflandirici = new();

        public YuzAlgilayici(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı:\n" + modelYolu);

            if (!siniflandirici.Load(modelYolu))
            {
                // OpenCV, Türkçe karakter içeren yolları açamayabilir: dosyayı güvenli bir klasöre kopyalayıp tekrar dene
                string guvenliKlasor = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "YMH219FaceRecognition");
                Directory.CreateDirectory(guvenliKlasor);
                string guvenliYol = Path.Combine(guvenliKlasor, "haarcascade_frontalface_default.xml");
                File.Copy(modelYolu, guvenliYol, true);

                if (!siniflandirici.Load(guvenliYol))
                    throw new InvalidOperationException("Yüz algılama modeli yüklenemedi. Dosya bozuk olabilir.");
            }
        }

        // Renkli görüntüyü gri tona çevirir ve ışık farklarını dengeler
        public static Mat GriYap(Mat renkli)
        {
            var gri = new Mat();
            Cv2.CvtColor(renkli, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);
            return gri;
        }

        // Gri görüntüdeki yüzlerin dikdörtgenlerini döndürür
        public Rect[] YuzleriBul(Mat gri)
        {
            return siniflandirici.DetectMultiScale(gri, 1.1, 5,
                HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(80, 80));
        }

        public void Dispose() => siniflandirici.Dispose();
    }
}