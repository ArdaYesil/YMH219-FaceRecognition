using OpenCvSharp;

namespace FaceRecognition.Services;

/// <summary>
/// Yerel örnek kümesi. Her etiket (kişi) için bir klasör vardır, içinde o kişinin yüz örnekleri bulunur:
///   Dataset\Ali\20261128_153012_123.png
///   Dataset\Veli\...
/// </summary>
public class FaceDataset
{
    public string RootPath { get; }

    public FaceDataset(string rootPath)
    {
        RootPath = rootPath;
    }

    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "Dataset");

    /// <summary>Etiket adını kontrol eder. Geçerliyse null, değilse hata mesajı döner.</summary>
    public static string? ValidateLabel(string? label)
    {
        if (string.IsNullOrWhiteSpace(label)) return "Etiket (kişi adı) boş olamaz.";
        if (label.Length > 30) return "Etiket en fazla 30 karakter olabilir.";
        if (label.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return "Etikette \\ / : * ? \" < > | karakterleri kullanılamaz.";
        return null;
    }

    /// <summary>Hazırlanmış (gri, 200x200) yüz örneğini etiketin klasörüne kaydeder.</summary>
    public string AddSample(string label, Mat preparedFace)
    {
        string? error = ValidateLabel(label);
        if (error != null) throw new FaceAppException(error);

        try
        {
            string folder = Path.Combine(RootPath, label.Trim());
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
            SaveImage(file, preparedFace);
            return file;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new FaceAppException("Örnek kaydedilemedi: " + ex.Message, ex);
        }
    }

    /// <summary>Her etiket ve örnek sayısı.</summary>
    public IReadOnlyList<(string Label, int Count)> GetLabels()
    {
        if (!Directory.Exists(RootPath)) return Array.Empty<(string, int)>();

        return Directory.GetDirectories(RootPath)
            .Select(dir => (Label: Path.GetFileName(dir), Count: Directory.GetFiles(dir, "*.png").Length))
            .Where(x => x.Count > 0)
            .OrderBy(x => x.Label, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    /// <summary>Tüm örnekleri (etiket, yüz) olarak okur. Okunamayan dosyalar atlanır.</summary>
    public IEnumerable<(string Label, Mat Face)> LoadSamples()
    {
        foreach (var (label, _) in GetLabels())
        {
            foreach (string file in Directory.GetFiles(Path.Combine(RootPath, label), "*.png"))
            {
                Mat? face = LoadImage(file, ImreadModes.Grayscale);
                if (face == null || face.Empty()) continue;

                if (face.Size() != FaceDetector.FaceSize)
                    Cv2.Resize(face, face, FaceDetector.FaceSize);

                yield return (label, face);
            }
        }
    }

    /// <summary>Bir etiketi ve tüm örneklerini siler.</summary>
    public void DeleteLabel(string label)
    {
        string folder = Path.Combine(RootPath, label);
        if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
    }

    // OpenCV'nin ImRead/ImWrite fonksiyonları Türkçe karakterli yollarda sorun çıkarabildiği için
    // dosya .NET ile okunur/yazılır, OpenCV yalnızca bellekte kodlar/çözer.

    public static Mat? LoadImage(string path, ImreadModes mode = ImreadModes.Color)
    {
        try
        {
            byte[] bytes = File.ReadAllBytes(path);
            Mat image = Cv2.ImDecode(bytes, mode);
            return image.Empty() ? null : image;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OpenCVException)
        {
            return null;
        }
    }

    public static void SaveImage(string path, Mat image)
    {
        Cv2.ImEncode(Path.GetExtension(path), image, out byte[] bytes);
        File.WriteAllBytes(path, bytes);
    }
}
