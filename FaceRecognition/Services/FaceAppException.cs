namespace FaceRecognition.Services;

/// <summary>
/// Kamera, model dosyası veya veri kümesiyle ilgili, kullanıcıya doğrudan gösterilebilecek anlaşılır hata.
/// </summary>
public class FaceAppException : Exception
{
    public FaceAppException(string message, Exception? inner = null)
        : base(message, inner)
    {
    }
}
