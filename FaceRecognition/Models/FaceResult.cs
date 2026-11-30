using OpenCvSharp;

namespace FaceRecognition.Models;

/// <summary>
/// Görüntüde bulunan tek bir yüz: konumu ve tanıma sonucu.
/// </summary>
/// <param name="Box">Yüzün görüntüdeki dikdörtgeni</param>
/// <param name="Label">Tahmin edilen etiket ("Bilinmiyor" olabilir)</param>
/// <param name="Distance">LBPH mesafesi: ne kadar küçükse o kadar benzer</param>
/// <param name="IsKnown">Mesafe eşik değerin altında mı?</param>
public record FaceResult(Rect Box, string Label, double Distance, bool IsKnown)
{
    /// <summary>Model henüz eğitilmediyse yalnızca algılama yapılır.</summary>
    public bool IsRecognized => !double.IsNaN(Distance);

    /// <summary>Mesafeyi 0-100 arası basit bir güven skoruna çevirir (100 = çok benzer).</summary>
    public int ConfidencePercent => IsRecognized ? (int)Math.Clamp(100 - Distance, 0, 100) : 0;

    public override string ToString() => IsRecognized
        ? $"{Label}  —  güven %{ConfidencePercent}  (mesafe {Distance:0.0})"
        : "Yüz algılandı (model eğitilmedi)";
}
