using OpenCvSharp;
using Size = OpenCvSharp.Size; // System.Drawing.Size ile karışmasın

namespace FaceRecognition.Services;

/// <summary>
/// Haar Cascade modeliyle görüntüdeki yüzleri bulur (yüz ALGILAMA: "burada bir yüz var").
/// Kimin yüzü olduğunu bulmak FaceRecognizerService'in işidir.
/// </summary>
public sealed class FaceDetector : IDisposable
{
    public const string CascadeFileName = "haarcascade_frontalface_default.xml";

    /// <summary>Tanıma için tüm yüzler bu boyuta getirilir.</summary>
    public static readonly Size FaceSize = new(200, 200);

    private readonly CascadeClassifier _cascade;

    public static string DefaultCascadePath =>
        Path.Combine(AppContext.BaseDirectory, "Data", CascadeFileName);

    /// <summary>Model dosyasını yükler. Dosya yoksa veya bozuksa FaceAppException fırlatır.</summary>
    public FaceDetector(string cascadePath)
    {
        if (!File.Exists(cascadePath))
            throw new FaceAppException("Yüz algılama model dosyası bulunamadı:\n" + cascadePath);

        try
        {
            _cascade = new CascadeClassifier(cascadePath);
        }
        catch (OpenCVException ex)
        {
            throw new FaceAppException("Yüz algılama model dosyası okunamadı (bozuk olabilir):\n" + cascadePath, ex);
        }

        if (_cascade.Empty())
        {
            _cascade.Dispose();
            throw new FaceAppException("Yüz algılama model dosyası okunamadı (bozuk olabilir):\n" + cascadePath);
        }
    }

    /// <summary>Renkli (BGR) görüntüdeki tüm yüzlerin dikdörtgenlerini döndürür.</summary>
    public Rect[] Detect(Mat bgrImage)
    {
        using Mat gray = ToGray(bgrImage);
        Cv2.EqualizeHist(gray, gray); // Işık farklarını azaltır

        int minSide = Math.Max(40, Math.Min(gray.Width, gray.Height) / 10);
        return _cascade.DetectMultiScale(
            gray,
            scaleFactor: 1.1,      // Her adımda görüntüyü %10 küçülterek farklı boyutlarda arar
            minNeighbors: 5,       // Yanlış algılamayı azaltmak için gereken komşu sayısı
            minSize: new Size(minSide, minSide));
    }

    /// <summary>
    /// Yüz bölgesini kesip gri tonlu, 200x200, histogramı eşitlenmiş hale getirir.
    /// Eğitimde ve tahminde AYNI ön işleme kullanılmalıdır.
    /// </summary>
    public static Mat PrepareFace(Mat bgrImage, Rect box)
    {
        Rect safe = box & new Rect(0, 0, bgrImage.Width, bgrImage.Height); // Görüntü dışına taşmasın
        using Mat crop = new Mat(bgrImage, safe);
        using Mat gray = ToGray(crop);
        var face = new Mat();
        Cv2.Resize(gray, face, FaceSize);
        Cv2.EqualizeHist(face, face);
        return face;
    }

    private static Mat ToGray(Mat image)
    {
        var gray = new Mat();
        if (image.Channels() == 1) image.CopyTo(gray);
        else Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
        return gray;
    }

    public void Dispose() => _cascade.Dispose();
}
