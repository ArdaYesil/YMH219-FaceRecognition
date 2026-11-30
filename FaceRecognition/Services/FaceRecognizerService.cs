using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition.Services;

/// <summary>
/// LBPH (Local Binary Patterns Histograms) yöntemiyle yüz TANIMA: "bu yüz kimin?".
/// Örnek kümesindeki yüzlerle eğitilir; yeni bir yüz için en yakın etiketi ve mesafeyi verir.
/// Kamera iş parçacığı tahmin yaparken arayüz yeniden eğitebileceği için erişim kilitle korunur.
/// </summary>
public sealed class FaceRecognizerService : IDisposable
{
    private readonly object _lock = new();
    private LBPHFaceRecognizer? _recognizer;
    private string[] _labelNames = Array.Empty<string>(); // sayı → etiket adı

    /// <summary>Bu mesafenin üstündeki tahminler "Bilinmiyor" sayılır.</summary>
    public double Threshold { get; set; } = 80;

    public bool IsTrained
    {
        get { lock (_lock) return _recognizer != null; }
    }

    public IReadOnlyList<string> Labels
    {
        get { lock (_lock) return _labelNames; }
    }

    /// <summary>
    /// Örnek kümesindeki tüm yüzlerle modeli baştan eğitir.
    /// Hiç örnek yoksa FaceAppException fırlatır. Eğitilen örnek sayısını döndürür.
    /// </summary>
    public int Train(FaceDataset dataset)
    {
        var faces = new List<Mat>();
        var labelIds = new List<int>();
        var names = new List<string>();

        try
        {
            foreach (var (label, face) in dataset.LoadSamples())
            {
                int id = names.IndexOf(label);
                if (id < 0)
                {
                    names.Add(label);
                    id = names.Count - 1;
                }
                faces.Add(face);
                labelIds.Add(id);
            }

            if (faces.Count == 0)
                throw new FaceAppException("Eğitim için hiç yüz örneği yok. Önce bir etiket yazıp 'Örnek Ekle' ile örnek toplayın.");

            var recognizer = LBPHFaceRecognizer.Create(radius: 1, neighbors: 8, gridX: 8, gridY: 8);
            recognizer.Train(faces, labelIds);

            lock (_lock)
            {
                _recognizer?.Dispose();
                _recognizer = recognizer;
                _labelNames = names.ToArray();
            }
            return faces.Count;
        }
        catch (OpenCVException ex)
        {
            throw new FaceAppException("Model eğitilemedi: " + ex.Message, ex);
        }
        finally
        {
            foreach (Mat face in faces) face.Dispose();
        }
    }

    /// <summary>
    /// Hazırlanmış yüz için tahmin yapar. Model eğitilmemişse null döner.
    /// </summary>
    public (string Label, double Distance, bool IsKnown)? Predict(Mat preparedFace)
    {
        lock (_lock)
        {
            if (_recognizer == null) return null;

            _recognizer.Predict(preparedFace, out int id, out double distance);
            bool known = id >= 0 && id < _labelNames.Length && distance <= Threshold;
            string label = known ? _labelNames[id] : "Bilinmiyor";
            return (label, distance, known);
        }
    }

    /// <summary>Modeli sıfırlar (örnekler silindiğinde).</summary>
    public void Reset()
    {
        lock (_lock)
        {
            _recognizer?.Dispose();
            _recognizer = null;
            _labelNames = Array.Empty<string>();
        }
    }

    public void Dispose() => Reset();
}
