namespace FaceRecognition;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        picView = new PictureBox();
        lblSource = new Label();
        lblStatus = new Label();
        grpSource = new GroupBox();
        btnCameraStart = new Button();
        btnCameraStop = new Button();
        btnSelectImage = new Button();
        grpResults = new GroupBox();
        lblFaceCount = new Label();
        lstFaces = new ListBox();
        btnSaveFaces = new Button();
        grpTraining = new GroupBox();
        lblLabel = new Label();
        txtLabel = new TextBox();
        btnAddSample = new Button();
        lstLabels = new ListBox();
        btnTrain = new Button();
        btnDeleteLabel = new Button();
        lblThreshold = new Label();
        nudThreshold = new NumericUpDown();
        lblModelState = new Label();
        ((System.ComponentModel.ISupportInitialize)picView).BeginInit();
        grpSource.SuspendLayout();
        grpResults.SuspendLayout();
        grpTraining.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudThreshold).BeginInit();
        SuspendLayout();
        //
        // picView
        //
        picView.BackColor = Color.FromArgb(30, 30, 30);
        picView.BorderStyle = BorderStyle.FixedSingle;
        picView.Location = new Point(12, 12);
        picView.Name = "picView";
        picView.Size = new Size(640, 480);
        picView.SizeMode = PictureBoxSizeMode.Zoom;
        picView.TabStop = false;
        //
        // lblSource
        //
        lblSource.ForeColor = Color.DimGray;
        lblSource.Location = new Point(12, 498);
        lblSource.Name = "lblSource";
        lblSource.Size = new Size(640, 22);
        lblSource.Text = "Kaynak: yok — kamerayı başlatın veya bir görüntü seçin.";
        //
        // lblStatus
        //
        lblStatus.BackColor = Color.DimGray;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.White;
        lblStatus.Location = new Point(12, 524);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(640, 32);
        lblStatus.Text = "● Hazır";
        lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        //
        // grpSource
        //
        grpSource.Controls.Add(btnCameraStart);
        grpSource.Controls.Add(btnCameraStop);
        grpSource.Controls.Add(btnSelectImage);
        grpSource.Location = new Point(666, 6);
        grpSource.Name = "grpSource";
        grpSource.Size = new Size(322, 104);
        grpSource.Text = "Görüntü Kaynağı";
        //
        // btnCameraStart
        //
        btnCameraStart.BackColor = Color.FromArgb(46, 125, 50);
        btnCameraStart.FlatStyle = FlatStyle.Flat;
        btnCameraStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCameraStart.ForeColor = Color.White;
        btnCameraStart.Location = new Point(12, 24);
        btnCameraStart.Name = "btnCameraStart";
        btnCameraStart.Size = new Size(145, 34);
        btnCameraStart.Text = "● Kamera Başlat";
        btnCameraStart.UseVisualStyleBackColor = false;
        btnCameraStart.Click += BtnCameraStart_Click;
        //
        // btnCameraStop
        //
        btnCameraStop.BackColor = Color.FromArgb(198, 40, 40);
        btnCameraStop.FlatStyle = FlatStyle.Flat;
        btnCameraStop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCameraStop.ForeColor = Color.White;
        btnCameraStop.Location = new Point(163, 24);
        btnCameraStop.Name = "btnCameraStop";
        btnCameraStop.Size = new Size(145, 34);
        btnCameraStop.Text = "■ Kamera Durdur";
        btnCameraStop.UseVisualStyleBackColor = false;
        btnCameraStop.Click += BtnCameraStop_Click;
        //
        // btnSelectImage
        //
        btnSelectImage.Location = new Point(12, 64);
        btnSelectImage.Name = "btnSelectImage";
        btnSelectImage.Size = new Size(296, 32);
        btnSelectImage.Text = "Görüntü Seç...";
        btnSelectImage.Click += BtnSelectImage_Click;
        //
        // grpResults
        //
        grpResults.Controls.Add(lblFaceCount);
        grpResults.Controls.Add(lstFaces);
        grpResults.Controls.Add(btnSaveFaces);
        grpResults.Location = new Point(666, 114);
        grpResults.Name = "grpResults";
        grpResults.Size = new Size(322, 172);
        grpResults.Text = "Algılanan Yüzler";
        //
        // lblFaceCount
        //
        lblFaceCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFaceCount.Location = new Point(12, 22);
        lblFaceCount.Name = "lblFaceCount";
        lblFaceCount.Size = new Size(296, 20);
        lblFaceCount.Text = "Yüz sayısı: 0";
        //
        // lstFaces
        //
        lstFaces.IntegralHeight = false;
        lstFaces.Location = new Point(12, 44);
        lstFaces.Name = "lstFaces";
        lstFaces.SelectionMode = SelectionMode.None;
        lstFaces.Size = new Size(296, 86);
        //
        // btnSaveFaces
        //
        btnSaveFaces.Location = new Point(12, 134);
        btnSaveFaces.Name = "btnSaveFaces";
        btnSaveFaces.Size = new Size(296, 30);
        btnSaveFaces.Text = "Algılanan Yüzleri Klasöre Kaydet";
        btnSaveFaces.Click += BtnSaveFaces_Click;
        //
        // grpTraining
        //
        grpTraining.Controls.Add(lblLabel);
        grpTraining.Controls.Add(txtLabel);
        grpTraining.Controls.Add(btnAddSample);
        grpTraining.Controls.Add(lstLabels);
        grpTraining.Controls.Add(btnTrain);
        grpTraining.Controls.Add(btnDeleteLabel);
        grpTraining.Controls.Add(lblThreshold);
        grpTraining.Controls.Add(nudThreshold);
        grpTraining.Controls.Add(lblModelState);
        grpTraining.Location = new Point(666, 290);
        grpTraining.Name = "grpTraining";
        grpTraining.Size = new Size(322, 266);
        grpTraining.Text = "Eğitim (yerel örnek küme)";
        //
        // lblLabel
        //
        lblLabel.AutoSize = true;
        lblLabel.Location = new Point(12, 22);
        lblLabel.Name = "lblLabel";
        lblLabel.Text = "Etiket (kişi adı):";
        //
        // txtLabel
        //
        txtLabel.Location = new Point(12, 42);
        txtLabel.MaxLength = 30;
        txtLabel.Name = "txtLabel";
        txtLabel.Size = new Size(180, 23);
        //
        // btnAddSample
        //
        btnAddSample.BackColor = Color.FromArgb(25, 118, 210);
        btnAddSample.FlatStyle = FlatStyle.Flat;
        btnAddSample.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAddSample.ForeColor = Color.White;
        btnAddSample.Location = new Point(198, 39);
        btnAddSample.Name = "btnAddSample";
        btnAddSample.Size = new Size(110, 29);
        btnAddSample.Text = "+ Örnek Ekle";
        btnAddSample.UseVisualStyleBackColor = false;
        btnAddSample.Click += BtnAddSample_Click;
        //
        // lstLabels
        //
        lstLabels.Font = new Font("Consolas", 9.75F);
        lstLabels.IntegralHeight = false;
        lstLabels.Location = new Point(12, 74);
        lstLabels.Name = "lstLabels";
        lstLabels.Size = new Size(296, 86);
        //
        // btnTrain
        //
        btnTrain.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnTrain.Location = new Point(12, 166);
        btnTrain.Name = "btnTrain";
        btnTrain.Size = new Size(145, 32);
        btnTrain.Text = "Modeli Eğit";
        btnTrain.Click += BtnTrain_Click;
        //
        // btnDeleteLabel
        //
        btnDeleteLabel.Location = new Point(163, 166);
        btnDeleteLabel.Name = "btnDeleteLabel";
        btnDeleteLabel.Size = new Size(145, 32);
        btnDeleteLabel.Text = "Seçili Etiketi Sil";
        btnDeleteLabel.Click += BtnDeleteLabel_Click;
        //
        // lblThreshold
        //
        lblThreshold.AutoSize = true;
        lblThreshold.Location = new Point(12, 210);
        lblThreshold.Name = "lblThreshold";
        lblThreshold.Text = "Tanıma eşiği (mesafe):";
        //
        // nudThreshold
        //
        nudThreshold.Location = new Point(150, 206);
        nudThreshold.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
        nudThreshold.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
        nudThreshold.Name = "nudThreshold";
        nudThreshold.Size = new Size(70, 23);
        nudThreshold.Value = new decimal(new int[] { 80, 0, 0, 0 });
        nudThreshold.ValueChanged += NudThreshold_ValueChanged;
        //
        // lblModelState
        //
        lblModelState.ForeColor = Color.DimGray;
        lblModelState.Location = new Point(12, 236);
        lblModelState.Name = "lblModelState";
        lblModelState.Size = new Size(296, 24);
        lblModelState.Text = "Model eğitilmedi.";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 566);
        Controls.Add(picView);
        Controls.Add(lblSource);
        Controls.Add(lblStatus);
        Controls.Add(grpSource);
        Controls.Add(grpResults);
        Controls.Add(grpTraining);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - OpenCV ile Yüz Algılama ve Tanıma";
        FormClosing += MainForm_FormClosing;
        Shown += MainForm_Shown;
        ((System.ComponentModel.ISupportInitialize)picView).EndInit();
        grpSource.ResumeLayout(false);
        grpResults.ResumeLayout(false);
        grpTraining.ResumeLayout(false);
        grpTraining.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudThreshold).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private PictureBox picView;
    private Label lblSource;
    private Label lblStatus;
    private GroupBox grpSource;
    private Button btnCameraStart;
    private Button btnCameraStop;
    private Button btnSelectImage;
    private GroupBox grpResults;
    private Label lblFaceCount;
    private ListBox lstFaces;
    private Button btnSaveFaces;
    private GroupBox grpTraining;
    private Label lblLabel;
    private TextBox txtLabel;
    private Button btnAddSample;
    private ListBox lstLabels;
    private Button btnTrain;
    private Button btnDeleteLabel;
    private Label lblThreshold;
    private NumericUpDown nudThreshold;
    private Label lblModelState;
}
