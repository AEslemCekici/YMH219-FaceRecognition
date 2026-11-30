# YMH219-FaceRecognition — OpenCV ile Yüz Algılama ve Tanıma

OpenCvSharp kütüphanesi kullanılarak kameradan veya dosyadan alınan görüntüde yüz bölgesini tespit eden ve küçük bir yerel örnek küme üzerinde LBPH algoritmasıyla yüz tanıma yapan Windows Forms uygulaması.

## Kullanılan Teknolojiler
- C# / .NET (Windows Forms)
- OpenCvSharp4.Windows (OpenCV + Face modülü)
- OpenCvSharp4.Extensions (Mat → Bitmap dönüşümü)
- Haar Cascade (haarcascade_frontalface_default.xml) — yüz algılama
- LBPH Face Recognizer — yüz tanıma

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/AEslemCekici/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.sln` dosyasını Visual Studio ile açın.
3. NuGet paketleri otomatik geri yüklenir (gerekirse: Çözüme sağ tık → NuGet Paketlerini Geri Yükle).
4. F5 ile çalıştırın.

## Nasıl Kullanılır
1. **Kamera Başlat** veya **Görsel Seç** ile görüntü alın.
2. **Etiket adı** yazıp **Yüz Kaydet**'e basın (kamerada 10 örnek otomatik kaydedilir, dosyada her görsel 1 örnek).
3. En az 2 farklı etiket için örnek toplayın.
4. **Modeli Eğit**'e basın. Algılanan yüzlerin üzerinde tahmin edilen etiket ve güven yüzdesi görünür.

## Özellikler
- Kamera Başlat / Durdur ve dosyadan görsel seçme
- Yüzlerin renkli dikdörtgen ve etiketle işaretlenmesi (turuncu: model yok, yeşil: tanındı, kırmızı: bilinmiyor)
- Uygulama içinden etiketli örnek yüz toplama ve etiket silme
- LBPH ile tanıma, güven yüzdesi ve mesafe değeri; eşik üstünde "Bilinmiyor"
- Algılanan yüz sayısı ve renkli durum göstergesi
- Kamera, model dosyası ve görsel hatalarında kullanıcıya anlaşılır mesaj
- Türkçe karakterli klasör yollarına karşı güvenli dosya okuma/yazma

## Proje Yapısı
- `YuzAlgilayici.cs` — Haar cascade modelini yükler, yüzleri bulur
- `YuzTaniyici.cs` — LBPH modelini eğitir ve tahmin yapar (`TahminSonucu` sınıfı ile)
- `OrnekDeposu.cs` — Örnek yüzleri `Ornekler/<Etiket>/` klasörlerinde saklar ve yükler
- `Form1.cs` — Arayüz, kamera döngüsü (Timer) ve kullanıcı işlemleri
- `Modeller/haarcascade_frontalface_default.xml` — Yüz algılama modeli

## Ekran Görüntüleri
**Ana ekran (ilk açılış)**

![Ana ekran](screenshots/ana-ekran.png)

**Model eğitildikten sonra tanınan yüz ve güven skoru**

![Yüz tanıma](screenshots/yuz-tanima.png)

**Eğitimde olmayan bir yüz: "Bilinmiyor"**

![Bilinmeyen yüz](screenshots/bilinmeyen-yuz.png)

## Bilinen Sınırlamalar
- LBPH az örnekle çalışır ancak ışık ve açı değişimlerine duyarlıdır; daha fazla örnek doğruluğu artırır.
- Güven yüzdesi LBPH mesafesinden yaklaşık olarak hesaplanır (eşik: 50).
- Model her açılışta kayıtlı örneklerden yeniden eğitilir, dosyaya kaydedilmez.
- Örnek yüzler gizlilik nedeniyle depoya eklenmez (bin klasöründe saklanır).
- Gizlilik (KVKK) nedeniyle gerçek kişi fotoğrafı yerine yapay zekâ ile üretilmiş, gerçek bir kişiye ait olmayan yüzler (thispersondoesnotexist.com) kullanılmıştır. Uygulama kendi yüzünüz veya gönüllü örneklerle de aynı şekilde çalışır.
- Yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmak içindir.

## Geliştirici
Ayşe Eslem Çekici — 250541026