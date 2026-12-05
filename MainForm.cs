namespace YMH219_ImageClassifier
{
    public partial class MainForm : Form
    {
        private static readonly string ModelPath = Path.Combine(AppContext.BaseDirectory, "Models", "FlowerModel.zip");

        private IImageClassifier? classifier;
        private List<BatchItem> batchResults = [];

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

        private async void btnBatch_Click(object? sender, EventArgs e)
        {
            if (classifier == null || folderBrowserDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string folderPath = folderBrowserDialog.SelectedPath;
            var batchClassifier = new BatchClassifier(classifier);
            var progress = new Progress<(int Done, int Total)>(p => lblStatus.Text = $"{p.Done}/{p.Total} resim işlendi...");

            batchResults = [];
            listViewBatch.Items.Clear();
            ClearResult();
            SetBusy(true, "Klasör taranıyor...");
            try
            {
                batchResults = await Task.Run(() => batchClassifier.ClassifyFolder(folderPath, progress));
                ShowBatchResults();

                if (batchResults.Count == 0)
                {
                    SetBusy(false, "Klasörde desteklenen resim bulunamadı.");
                    MessageBox.Show("Seçilen klasörde (.jpg, .jpeg, .png, .bmp) resim bulunamadı.", "Toplu tahmin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int failed = batchResults.Count(item => !item.Succeeded);
                SetBusy(false, $"{batchResults.Count} resim işlendi, {failed} dosyada hata.");
            }
            catch (Exception ex) when (ex is DirectoryNotFoundException or UnauthorizedAccessException or IOException)
            {
                SetBusy(false, "Klasör okunamadı.");
                MessageBox.Show(ex.Message, "Klasör hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SetBusy(false, "Toplu tahmin yapılamadı.");
                MessageBox.Show(ex.Message, "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listViewBatch_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listViewBatch.SelectedItems.Count == 0 || listViewBatch.SelectedItems[0].Tag is not BatchItem item)
            {
                return;
            }

            if (item.Result != null && TryShowImage(item.FilePath))
            {
                ShowResult(item.Result);
            }
            else
            {
                ClearResult();
                pictureBox.Image?.Dispose();
                pictureBox.Image = null;
                lblPrediction.Text = "Tahmin: hata";
                lblConfidence.Text = item.Error ?? string.Empty;
            }

            lblStatus.Text = item.FilePath;
        }

        private void btnSaveCsv_Click(object? sender, EventArgs e)
        {
            if (classifier == null || batchResults.Count == 0 || saveFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                CsvResultWriter.Save(saveFileDialog.FileName, batchResults, classifier.Labels);
                lblStatus.Text = $"Sonuçlar kaydedildi: {saveFileDialog.FileName}";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosya kaydedilemedi.\n\n{ex.Message}", "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            catch (ArgumentException)
            {
                ShowImageError("Seçilen dosya bir resim olarak açılamadı. Dosya bozuk ya da resim değil.");
                return false;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShowImageError($"Dosya okunamadı.\n\n{ex.Message}");
                return false;
            }
        }

        private void ShowImageError(string message)
        {
            pictureBox.Image?.Dispose();
            pictureBox.Image = null;
            lblStatus.Text = "Görüntü açılamadı.";
            MessageBox.Show(message, "Geçersiz dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void ShowBatchResults()
        {
            listViewBatch.BeginUpdate();
            listViewBatch.Items.Clear();
            foreach (BatchItem item in batchResults)
            {
                string prediction = item.Result?.PredictedLabel ?? "hata";
                string confidence = item.Result != null ? item.Result.Confidence.ToString("P1") : "-";
                var row = new ListViewItem([Path.GetFileName(item.FilePath), prediction, confidence]) { Tag = item };
                listViewBatch.Items.Add(row);
            }
            listViewBatch.EndUpdate();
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
            btnBatch.Enabled = !busy && classifier != null;
            btnSaveCsv.Enabled = !busy && batchResults.Count > 0;
            listViewBatch.Enabled = !busy;
            lblStatus.Text = status;
        }
    }
}
