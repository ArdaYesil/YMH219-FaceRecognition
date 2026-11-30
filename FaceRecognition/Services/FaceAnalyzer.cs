using System.Drawing.Drawing2D;
using FaceRecognition.Models;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition.Services;

/// <summary>Bir karenin analiz sonucu: üzerine çizim yapılmış resim, bulunan yüzler ve en büyük yüz.</summary>
public sealed class AnalysisResult : IDisposable
{
    public required Bitmap Image { get; init; }
    public required IReadOnlyList<FaceResult> Faces { get; init; }

    /// <summary>En büyük yüzün hazırlanmış hali ("Örnek Ekle" için). Yüz yoksa null.</summary>
    public Mat? LargestFace { get; init; }

    /// <summary>Tüm yüzlerin hazırlanmış halleri ("Yüzleri Kaydet" için).</summary>
    public required IReadOnlyList<Mat> PreparedFaces { get; init; }

    public void Dispose()
    {
        Image.Dispose();
        foreach (Mat face in PreparedFaces) face.Dispose();
    }
}

/// <summary>
/// Algılama + tanıma + çizim adımlarını birleştirir.
/// Kamera karesi de, dosyadan seçilen resim de aynı Analyze metodundan geçer.
/// </summary>
public class FaceAnalyzer
{
    private readonly FaceDetector _detector;
    private readonly FaceRecognizerService _recognizer;

    public FaceAnalyzer(FaceDetector detector, FaceRecognizerService recognizer)
    {
        _detector = detector;
        _recognizer = recognizer;
    }

    public AnalysisResult Analyze(Mat bgrImage)
    {
        Rect[] boxes = _detector.Detect(bgrImage);
        var faces = new List<FaceResult>();
        var prepared = new List<Mat>();

        foreach (Rect box in boxes)
        {
            Mat face = FaceDetector.PrepareFace(bgrImage, box);
            prepared.Add(face);

            var prediction = _recognizer.Predict(face);
            faces.Add(prediction is { } p
                ? new FaceResult(box, p.Label, p.Distance, p.IsKnown)
                : new FaceResult(box, "Yüz", double.NaN, false));
        }

        Bitmap image = BitmapConverter.ToBitmap(bgrImage);
        DrawFaces(image, faces);

        Mat? largest = faces.Count == 0
            ? null
            : prepared[faces.IndexOf(faces.MaxBy(f => f.Box.Width * f.Box.Height)!)];

        return new AnalysisResult { Image = image, Faces = faces, PreparedFaces = prepared, LargestFace = largest };
    }

    /// <summary>
    /// Yüzleri dikdörtgenle işaretler ve etiketi yazar.
    /// OpenCV'nin PutText fonksiyonu Türkçe karakter (ş, ğ, ı...) yazamadığı için GDI+ kullanılır.
    /// </summary>
    private static void DrawFaces(Bitmap image, IReadOnlyList<FaceResult> faces)
    {
        using Graphics g = Graphics.FromImage(image);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float fontSize = Math.Max(10f, image.Width / 50f);
        using var font = new Font("Segoe UI", fontSize, FontStyle.Bold);

        foreach (FaceResult face in faces)
        {
            Color color = !face.IsRecognized ? Color.DeepSkyBlue
                        : face.IsKnown ? Color.LimeGreen
                        : Color.OrangeRed;

            using var pen = new Pen(color, Math.Max(2f, image.Width / 250f));
            g.DrawRectangle(pen, face.Box.X, face.Box.Y, face.Box.Width, face.Box.Height);

            string text = face.IsRecognized ? $"{face.Label}  %{face.ConfidencePercent}" : "Yüz";
            SizeF size = g.MeasureString(text, font);
            float y = Math.Max(0, face.Box.Y - size.Height);

            using var background = new SolidBrush(color);
            g.FillRectangle(background, face.Box.X, y, size.Width, size.Height);
            g.DrawString(text, font, Brushes.Black, face.Box.X, y);
        }
    }
}
