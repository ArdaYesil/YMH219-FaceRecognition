using FaceRecognition.Services;
using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Ana pencere. Kamera ya da dosyadan gelen görüntüyü FaceAnalyzer'a verir,
/// sonucu PictureBox'ta gösterir; örnek toplama ve model eğitimi buradan yönetilir.
/// </summary>
public partial class MainForm : Form
{
    private record LabelItem(string Label, int Count)
    {
        public override string ToString() => $"{Label,-18} {Count,3} örnek";
    }

    private readonly FaceDataset _dataset = new(FaceDataset.DefaultPath);
    private readonly FaceRecognizerService _recognizer = new();
    private readonly CameraService _camera = new();
    private readonly FaceDetector? _detector;
    private readonly FaceAnalyzer? _analyzer;
    private readonly string? _startupError;

    private AnalysisResult? _current;     // Ekranda gösterilen son sonuç
    private Mat? _stillImage;             // Dosyadan seçilen görüntü (eğitimden sonra yeniden analiz için)
    private int _frameBusy;               // 1 = bir kare işleniyor, yenisi atlanır
    private bool _closing;

    public MainForm()
    {
        InitializeComponent();

        foreach (var button in new[] { btnCameraStart, btnCameraStop, btnAddSample })
            button.Tag = button.BackColor;

        try
        {
            _detector = new FaceDetector(FaceDetector.DefaultCascadePath);
            _analyzer = new FaceAnalyzer(_detector, _recognizer);
        }
        catch (FaceAppException ex)
        {
            _startupError = ex.Message; // Pencere açılınca kullanıcıya gösterilir
        }
        catch (TypeInitializationException ex)
        {
            _startupError = "OpenCV kütüphanesi yüklenemedi (OpenCvSharpExtern.dll). Uygulama 64 bit Windows gerektirir.\n" + ex.Message;
        }

        _camera.FrameCaptured += Camera_FrameCaptured;
        _camera.CameraFailed += (s, msg) => RunOnUi(async () =>
        {
            await _camera.StopAsync();
            UpdateUi();
            ShowError(msg);
        });

        _recognizer.Threshold = (double)nudThreshold.Value;
        RefreshLabels();
        UpdateUi();
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        if (_startupError != null)
        {
            SetStatus("✖ Model dosyası yüklenemedi — algılama yapılamaz", Color.Firebrick);
            ShowError(_startupError);
            return;
        }

        // Daha önce toplanmış örnekler varsa modeli hemen eğit
        if (_dataset.GetLabels().Count > 0) TrainModel(showMessages: false);
    }

    // ------------------------------------------------------------------
    // Kamera
    // ------------------------------------------------------------------

    private void BtnCameraStart_Click(object? sender, EventArgs e)
    {
        if (_analyzer == null) { ShowError(_startupError!); return; }

        ClearStillImage();
        SetStatus("Kamera açılıyor...", Color.SteelBlue);
        Refresh();

        try
        {
            _camera.Start();
            lblSource.Text = "Kaynak: kamera (canlı)";
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message);
        }
        UpdateUi();
    }

    private async void BtnCameraStop_Click(object? sender, EventArgs e)
    {
        btnCameraStop.Enabled = false;
        await _camera.StopAsync();
        lblSource.Text = "Kaynak: kamera durduruldu (son kare gösteriliyor)";
        UpdateUi();
    }

    /// <summary>
    /// ARKA PLAN iş parçacığında çalışır. Önceki kare hâlâ işleniyorsa yeni kare atlanır;
    /// böylece işlem kameradan yavaşsa kareler birikmez.
    /// </summary>
    private void Camera_FrameCaptured(object? sender, Mat frame)
    {
        using (frame)
        {
            if (_closing || _analyzer == null || Interlocked.Exchange(ref _frameBusy, 1) == 1) return;

            AnalysisResult result;
            try
            {
                Cv2.Flip(frame, frame, FlipMode.Y); // Ayna görüntüsü: kullanıcıya daha doğal gelir
                result = _analyzer.Analyze(frame);
            }
            catch (OpenCVException)
            {
                Interlocked.Exchange(ref _frameBusy, 0);
                return;
            }

            RunOnUi(() => ShowResult(result), onSkipped: result.Dispose);
        }
    }

    // ------------------------------------------------------------------
    // Görüntü dosyası
    // ------------------------------------------------------------------

    private async void BtnSelectImage_Click(object? sender, EventArgs e)
    {
        if (_analyzer == null) { ShowError(_startupError!); return; }

        using var dialog = new OpenFileDialog
        {
            Title = "Yüz içeren bir görüntü seçin",
            Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        await _camera.StopAsync();

        Mat? image = FaceDataset.LoadImage(dialog.FileName);
        if (image == null)
        {
            ShowError("Görüntü okunamadı. Dosya bozuk ya da desteklenmeyen bir biçimde olabilir:\n" + dialog.FileName);
            UpdateUi();
            return;
        }

        ClearStillImage();
        _stillImage = image;
        lblSource.Text = "Kaynak: " + Path.GetFileName(dialog.FileName) + $"  ({image.Width}x{image.Height})";
        AnalyzeStillImage();
        UpdateUi();
    }

    private void AnalyzeStillImage()
    {
        if (_stillImage == null || _analyzer == null) return;
        Interlocked.Exchange(ref _frameBusy, 1);
        ShowResult(_analyzer.Analyze(_stillImage));
    }

    private void ClearStillImage()
    {
        _stillImage?.Dispose();
        _stillImage = null;
    }

    // ------------------------------------------------------------------
    // Sonucu gösterme
    // ------------------------------------------------------------------

    private void ShowResult(AnalysisResult result)
    {
        AnalysisResult? old = _current;
        _current = result;
        picView.Image = result.Image;
        old?.Dispose(); // Önceki resmi bellekten at

        lblFaceCount.Text = $"Yüz sayısı: {result.Faces.Count}";
        lstFaces.BeginUpdate();
        lstFaces.Items.Clear();
        for (int i = 0; i < result.Faces.Count; i++)
            lstFaces.Items.Add($"{i + 1}. {result.Faces[i]}");
        lstFaces.EndUpdate();

        Interlocked.Exchange(ref _frameBusy, 0);
        UpdateStatus();
    }

    // ------------------------------------------------------------------
    // Eğitim
    // ------------------------------------------------------------------

    private void BtnAddSample_Click(object? sender, EventArgs e)
    {
        string label = txtLabel.Text.Trim();
        string? error = FaceDataset.ValidateLabel(label);
        if (error != null) { ShowWarning(error); txtLabel.Focus(); return; }

        Mat? face = _current?.LargestFace;
        if (face == null)
        {
            ShowWarning("Görüntüde yüz algılanmadı. Kamerayı başlatın veya yüz içeren bir görüntü seçin.");
            return;
        }

        try
        {
            _dataset.AddSample(label, face);
            RefreshLabels();
            lblModelState.ForeColor = Color.DarkOrange;
            lblModelState.Text = $"'{label}' için örnek eklendi. Bitince 'Modeli Eğit'e basın.";
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void BtnTrain_Click(object? sender, EventArgs e) => TrainModel(showMessages: true);

    private void TrainModel(bool showMessages)
    {
        UseWaitCursor = true;
        try
        {
            int count = _recognizer.Train(_dataset);
            int labels = _recognizer.Labels.Count;
            lblModelState.ForeColor = Color.FromArgb(46, 125, 50);
            lblModelState.Text = $"✔ Model eğitildi: {labels} etiket, {count} örnek.";

            if (showMessages && labels < 2)
            {
                ShowWarning("Model tek etiketle eğitildi. Tanımanın anlamlı olması için en az iki farklı etiket " +
                            "(ya da kendi yüzünüzün farklı örnekleri) önerilir.");
            }
            AnalyzeStillImage(); // Görüntü modundaysak etiketler hemen güncellensin
        }
        catch (FaceAppException ex)
        {
            lblModelState.ForeColor = Color.Firebrick;
            lblModelState.Text = "Model eğitilmedi.";
            if (showMessages) ShowWarning(ex.Message);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void BtnDeleteLabel_Click(object? sender, EventArgs e)
    {
        if (lstLabels.SelectedItem is not LabelItem item)
        {
            ShowWarning("Silmek için listeden bir etiket seçin.");
            return;
        }

        var answer = MessageBox.Show($"'{item.Label}' etiketi ve {item.Count} örneği silinecek. Emin misiniz?",
            "Etiketi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            _dataset.DeleteLabel(item.Label);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("Etiket silinemedi: " + ex.Message);
            return;
        }

        RefreshLabels();
        _recognizer.Reset();
        if (_dataset.GetLabels().Count > 0) TrainModel(showMessages: false);
        else
        {
            lblModelState.ForeColor = Color.DimGray;
            lblModelState.Text = "Model eğitilmedi.";
            AnalyzeStillImage();
        }
    }

    private void NudThreshold_ValueChanged(object? sender, EventArgs e)
    {
        _recognizer.Threshold = (double)nudThreshold.Value;
        AnalyzeStillImage();
    }

    private void RefreshLabels()
    {
        lstLabels.BeginUpdate();
        lstLabels.Items.Clear();
        foreach (var (label, count) in _dataset.GetLabels())
            lstLabels.Items.Add(new LabelItem(label, count));
        lstLabels.EndUpdate();
    }

    // ------------------------------------------------------------------
    // Algılanan yüzleri kaydetme (isteğe bağlı geliştirme)
    // ------------------------------------------------------------------

    private void BtnSaveFaces_Click(object? sender, EventArgs e)
    {
        var faces = _current?.PreparedFaces;
        if (faces == null || faces.Count == 0)
        {
            ShowWarning("Kaydedilecek yüz yok.");
            return;
        }

        try
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "DetectedFaces");
            Directory.CreateDirectory(folder);
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            for (int i = 0; i < faces.Count; i++)
                FaceDataset.SaveImage(Path.Combine(folder, $"{stamp}_{i + 1}.png"), faces[i]);

            MessageBox.Show($"{faces.Count} yüz kaydedildi:\n{folder}", "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OpenCVException)
        {
            ShowError("Yüzler kaydedilemedi: " + ex.Message);
        }
    }

    // ------------------------------------------------------------------
    // Arayüz yardımcıları
    // ------------------------------------------------------------------

    private void UpdateUi()
    {
        bool ready = _analyzer != null;
        bool running = _camera.IsRunning;

        btnCameraStart.Enabled = ready && !running;
        btnCameraStop.Enabled = running;
        btnSelectImage.Enabled = ready;
        btnAddSample.Enabled = ready;
        btnTrain.Enabled = btnDeleteLabel.Enabled = ready;

        foreach (var button in new[] { btnCameraStart, btnCameraStop, btnAddSample })
            button.BackColor = button.Enabled ? (Color)button.Tag! : Color.Silver;

        UpdateStatus();
    }

    private void UpdateStatus()
    {
        if (_analyzer == null) return;

        int faces = _current?.Faces.Count ?? 0;
        string mode = _camera.IsRunning ? "● KAMERA AÇIK" : _stillImage != null ? "GÖRÜNTÜ ANALİZİ" : "● Hazır";
        Color color = _camera.IsRunning ? Color.Firebrick : _stillImage != null ? Color.SteelBlue : Color.DimGray;
        SetStatus(_camera.IsRunning || _stillImage != null ? $"{mode} — {faces} yüz algılandı" : mode, color);
    }

    private void SetStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.BackColor = color;
    }

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void ShowWarning(string message) =>
        MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>
    /// Kamera karesi arka plan iş parçacığından gelir; PictureBox yalnızca UI iş parçacığından
    /// güncellenebildiği için BeginInvoke kullanılır. Form kapanıyorsa onSkipped çalışır.
    /// </summary>
    private void RunOnUi(Action action, Action? onSkipped = null)
    {
        if (_closing || IsDisposed || !IsHandleCreated)
        {
            onSkipped?.Invoke();
            return;
        }
        if (InvokeRequired) BeginInvoke(action);
        else action();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _closing = true;
        _camera.Dispose();
        picView.Image = null;
        _current?.Dispose();
        ClearStillImage();
        _recognizer.Dispose();
        _detector?.Dispose();
    }
}
