namespace YMH219_ImageClassifier
{
    public partial class MainForm : Form
    {
        private static readonly string ModelPath = Path.Combine(AppContext.BaseDirectory, "Models", "FlowerModel.zip");

        private IImageClassifier? classifier;

        public MainForm()
        {
            InitializeComponent();
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            SetBusy(true, "Model yükleniyor...");
            try
            {
                classifier = await Task.Run(() => new MlNetImageClassifier(ModelPath));
                SetBusy(false, $"Model hazır. Sınıflar: {string.Join(", ", classifier.Labels)}");
            }
            catch (Exception ex)
            {
                SetBusy(false, "Model yüklenemedi.");
                MessageBox.Show($"{ex.Message}\n\n{ModelPath}", "Model hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSelectImage_Click(object? sender, EventArgs e)
        {
            if (classifier == null || openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string imagePath = openFileDialog.FileName;
            ClearResult();

            if (!TryShowImage(imagePath))
            {
                return;
            }

            SetBusy(true, "Tahmin ediliyor...");
            try
            {
                ClassificationResult result = await Task.Run(() => classifier.Classify(imagePath));
                ShowResult(result);
                SetBusy(false, Path.GetFileName(imagePath));
            }
            catch (Exception ex) when (ex is FileNotFoundException or InvalidImageException)
            {
                SetBusy(false, "Tahmin yapılamadı.");
                MessageBox.Show(ex.Message, "Geçersiz dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SetBusy(false, "Tahmin yapılamadı.");
                MessageBox.Show(ex.Message, "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            classifier?.Dispose();
            pictureBox.Image?.Dispose();
        }

        private bool TryShowImage(string imagePath)
        {
            try
            {
                using FileStream stream = File.OpenRead(imagePath);
                using Image image = Image.FromStream(stream);
                pictureBox.Image?.Dispose();
                pictureBox.Image = new Bitmap(image);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                pictureBox.Image?.Dispose();
                pictureBox.Image = null;
                lblStatus.Text = "Görüntü açılamadı.";
                MessageBox.Show($"Seçilen dosya bir resim olarak açılamadı.\n\n{ex.Message}", "Geçersiz dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void ShowResult(ClassificationResult result)
        {
            lblPrediction.Text = $"Tahmin: {result.PredictedLabel}";
            lblConfidence.Text = $"Güven: {result.Confidence:P1}";

            listViewScores.BeginUpdate();
            listViewScores.Items.Clear();
            foreach (LabelScore score in result.Scores)
            {
                listViewScores.Items.Add(new ListViewItem([score.Label, score.Probability.ToString("P1")]));
            }
            listViewScores.EndUpdate();
        }

        private void ClearResult()
        {
            lblPrediction.Text = "Tahmin: -";
            lblConfidence.Text = "Güven: -";
            listViewScores.Items.Clear();
        }

        private void SetBusy(bool busy, string status)
        {
            UseWaitCursor = busy;
            btnSelectImage.Enabled = !busy && classifier != null;
            lblStatus.Text = status;
        }
    }
}
