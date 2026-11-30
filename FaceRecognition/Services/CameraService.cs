using OpenCvSharp;

namespace FaceRecognition.Services;

/// <summary>
/// Kameradan sürekli kare okur. Okuma arka plandaki bir görevde (Task) yapılır,
/// böylece arayüz donmaz. Her yeni kare FrameCaptured olayıyla bildirilir.
/// </summary>
public sealed class CameraService : IDisposable
{
    private VideoCapture? _capture;
    private CancellationTokenSource? _cts;
    private Task? _loop;

    public bool IsRunning => _capture != null;

    /// <summary>
    /// Yeni kare geldi. Olayı dinleyen, kareyi işledikten sonra Dispose etmekten sorumludur.
    /// Bu olay ARKA PLAN iş parçacığında tetiklenir.
    /// </summary>
    public event EventHandler<Mat>? FrameCaptured;

    /// <summary>Kamera beklenmedik şekilde durdu (parametre: sebep).</summary>
    public event EventHandler<string>? CameraFailed;

    /// <summary>Kamerayı açar. Açılamazsa FaceAppException fırlatır.</summary>
    public void Start(int cameraIndex = 0)
    {
        if (IsRunning) return;

        // DirectShow Windows'ta kamerayı daha hızlı açar
        var capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
        if (!capture.IsOpened())
        {
            capture.Dispose();
            throw new FaceAppException(
                "Kamera açılamadı. Bilgisayarda kamera olduğundan, başka bir uygulamanın kamerayı kullanmadığından " +
                "ve Windows Ayarlar > Gizlilik ve güvenlik > Kamera bölümünde masaüstü uygulamalarına izin verildiğinden emin olun.");
        }

        capture.Set(VideoCaptureProperties.FrameWidth, 640);
        capture.Set(VideoCaptureProperties.FrameHeight, 480);

        _capture = capture;
        _cts = new CancellationTokenSource();
        _loop = Task.Run(() => CaptureLoop(capture, _cts.Token));
    }

    /// <summary>Kamerayı kapatır ve okuma döngüsünün bitmesini bekler.</summary>
    public async Task StopAsync()
    {
        if (!IsRunning) return;

        _cts?.Cancel();
        if (_loop != null)
        {
            try { await _loop; } catch (OperationCanceledException) { }
        }

        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
        _loop = null;
    }

    private void CaptureLoop(VideoCapture capture, CancellationToken ct)
    {
        int emptyFrames = 0;

        while (!ct.IsCancellationRequested)
        {
            var frame = new Mat();
            if (!capture.Read(frame) || frame.Empty())
            {
                frame.Dispose();
                if (++emptyFrames > 50) // ~2-3 saniye boyunca görüntü gelmedi
                {
                    CameraFailed?.Invoke(this, "Kameradan görüntü alınamıyor. Kamera bağlantısı kopmuş olabilir.");
                    return;
                }
                Thread.Sleep(50);
                continue;
            }

            emptyFrames = 0;
            FrameCaptured?.Invoke(this, frame);
        }
    }

    public void Dispose()
    {
        _cts?.Cancel();
        try { _loop?.Wait(1000); } catch (AggregateException) { }
        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
    }
}
