# YMH219-FaceRecognition

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi: **OpenCvSharp** ile kameradan veya dosyadan alınan görüntüde **yüz algılama** ve küçük bir yerel örnek küme üzerinde **yüz tanıma** yapan Windows Forms uygulaması.

## Kapsam ve Güvenlik Sınırı

Bu çalışma yalnızca ders kapsamında, **yerel ve gönüllü örneklerle** yapılmıştır:
- Görüntüler ve yüz örnekleri yalnızca bu bilgisayarda saklanır, hiçbir yere gönderilmez.
- Kamera yalnızca kullanıcı **Kamera Başlat**'a bastığında açılır ve arayüzde açıkça gösterilir.
- Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya uzaktan izleme amacıyla kullanılmamalıdır.

## Kullanılan Teknolojiler / NuGet Paketleri

| Paket | Kullanım amacı |
|---|---|
| **OpenCvSharp4** `4.10.0.20241108` | OpenCV'nin C# arayüzü (Mat, CascadeClassifier, VideoCapture, LBPHFaceRecognizer) |
| **OpenCvSharp4.runtime.win** | Windows için OpenCV yerel kütüphanesi (contrib `face` modülü dahil) |
| **OpenCvSharp4.Extensions** | `Mat` → `Bitmap` dönüşümü (PictureBox'ta göstermek için) |
| `haarcascade_frontalface_default.xml` | OpenCV'nin hazır yüz algılama modeli (`FaceRecognition/Data/`) |

C# / .NET 8 (`net8.0-windows`), Windows Forms.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/<kullanici-adi>/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.sln` dosyasını Visual Studio ile açın (NuGet paketleri otomatik yüklenir).
3. `F5` ile çalıştırın. Komut satırından: `dotnet run --project FaceRecognition`

**Gereksinimler:** 64 bit Windows 10/11. Kamera için *Ayarlar → Gizlilik ve güvenlik → Kamera* bölümünde masaüstü uygulamalarına izin verilmeli.

## Kullanım

1. **Kamera Başlat** ya da **Görüntü Seç...** ile bir görüntü kaynağı seçin. Algılanan yüzler dikdörtgenle işaretlenir.
2. **Etiket** kutusuna kişinin adını yazın, yüz görünürken **+ Örnek Ekle**'ye birkaç kez basın. Farklı açılardan 10-20 örnek önerilir.
3. En az iki kişi (ya da kendi yüzünüzün farklı örnekleri) için örnek toplayın ve **Modeli Eğit**'e basın.
4. Artık her yüzün üstünde tahmin edilen etiket ve **güven skoru** görünür. Eşik değerinden uzak yüzler **Bilinmiyor** olarak işaretlenir.

Renkler: **mavi** = yalnızca algılandı (model eğitilmedi), **yeşil** = tanındı, **turuncu** = bilinmiyor.

## Temel Özellikler

- Kamera görüntüsü veya seçilen resim uygulama içinde gösterilir.
- Yüz algılandığında yüz bölgesi **dikdörtgenle** işaretlenir.
- Yerel örnek küme (`Dataset/<etiket>/*.png`) ile **LBPH** tabanlı tanıma yapılır.
- Tahmin edilen **etiket ve güven skoru** hem görüntü üzerinde hem listede gösterilir.
- **Kamera Başlat / Durdur** ve **Görüntü Seç** işlevleri.
- Kamera açılamazsa, model dosyası yoksa veya bozuksa, görüntü okunamazsa, örnek yokken eğitim istenirse uygulama kapanmadan anlaşılır hata gösterilir.
- *İsteğe bağlı:* algılanan yüzleri ayrı klasöre (`DetectedFaces/`) kaydetme.
- *İsteğe bağlı:* aynı karede **birden fazla yüzü** işaretleme.
- *İsteğe bağlı:* etiket girip örnek ekleme, etiket silme ve yeniden eğitme ekranı.

## Nasıl Çalışır?

1. **Algılama (Haar Cascade):** Görüntü gri tona çevrilir, histogramı eşitlenir. `CascadeClassifier.DetectMultiScale` görüntüyü farklı ölçeklerde tarayıp yüz olan bölgeleri bulur.
2. **Ön işleme:** Her yüz kesilir, gri tona çevrilir, 200x200 boyutuna getirilir ve histogramı eşitlenir. Eğitim ve tahminde aynı işlem uygulanır.
3. **Tanıma (LBPH):** Her pikselin komşularıyla karşılaştırılmasından elde edilen yerel desenlerin histogramları çıkarılır. Yeni yüzün histogramı, eğitimdeki yüzlerinkiyle karşılaştırılır. En yakın etiket ve **mesafe** döner: mesafe küçükse benzerlik yüksektir. Güven skoru = `100 - mesafe`.
4. **Gösterim:** Sonuçlar GDI+ ile resmin üzerine çizilir (OpenCV'nin `PutText` fonksiyonu Türkçe karakter yazamadığı için). Kamera kareleri arka planda işlenir, arayüze `BeginInvoke` ile aktarılır.

## Proje Yapısı

```
FaceRecognition/
├── Program.cs
├── MainForm.cs / MainForm.Designer.cs   Arayüz, kamera/görüntü akışı, eğitim ekranı
├── Models/
│   └── FaceResult.cs                    Bir yüzün konumu, etiketi, mesafesi, güven skoru
├── Services/
│   ├── CameraService.cs                 VideoCapture ile arka planda kare okuma
│   ├── FaceDetector.cs                  Haar Cascade ile yüz algılama + ön işleme
│   ├── FaceRecognizerService.cs         LBPH ile eğitim ve tahmin
│   ├── FaceDataset.cs                   Yerel örnek küme (Dataset klasörü)
│   ├── FaceAnalyzer.cs                  Algılama + tanıma + çizim
│   └── FaceAppException.cs              Kullanıcıya gösterilecek anlaşılır hata
└── Data/haarcascade_frontalface_default.xml
```

## Ekran Görüntüleri

| Başlangıç | Kamera ile algılama ve tanıma |
|---|---|
| ![Başlangıç](docs/01-baslangic.png) | ![Kamera ile tanıma](docs/02-kamera-tanima.png) |

> Kamera ekran görüntüsünde öğrencinin yüzü gizlilik için **sonradan bulanıklaştırılmıştır**; uygulamanın kendisi yüzleri normal şekilde gösterir. Yeşil çerçeve, tahmin edilen etiket ve güven skoru uygulamanın gerçek çıktısıdır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Haar Cascade önden bakan yüzlerde iyi çalışır; profilden, çok karanlık ya da çok eğik yüzleri kaçırabilir.
- LBPH basit bir yöntemdir; ışık değişimine ve az örneğe duyarlıdır. Farklı ışık ve açılardan örnek toplamak doğruluğu artırır.
- Örnek küme ve kaydedilen yüzler uygulamanın çalıştığı klasörde (`Dataset/`, `DetectedFaces/`) tutulur ve depoya eklenmez.

## Öğrenci

- **Ad Soyad:** Arda Yeşil
- **Öğrenci No:** 250542013
