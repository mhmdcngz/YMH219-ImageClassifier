namespace YMH219_ImageClassifier
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox = new PictureBox();
            btnSelectImage = new Button();
            btnBatch = new Button();
            lblPrediction = new Label();
            lblConfidence = new Label();
            lblScores = new Label();
            listViewScores = new ListView();
            colLabel = new ColumnHeader();
            colProbability = new ColumnHeader();
            lblBatch = new Label();
            listViewBatch = new ListView();
            colBatchFile = new ColumnHeader();
            colBatchPrediction = new ColumnHeader();
            colBatchConfidence = new ColumnHeader();
            btnSaveCsv = new Button();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            openFileDialog = new OpenFileDialog();
            folderBrowserDialog = new FolderBrowserDialog();
            saveFileDialog = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // pictureBox
            //
            pictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox.BackColor = SystemColors.ControlLight;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.Location = new Point(12, 12);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(520, 554);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            //
            // btnSelectImage
            //
            btnSelectImage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSelectImage.Enabled = false;
            btnSelectImage.Location = new Point(548, 12);
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new Size(300, 40);
            btnSelectImage.TabIndex = 1;
            btnSelectImage.Text = "Resim Seç...";
            btnSelectImage.UseVisualStyleBackColor = true;
            btnSelectImage.Click += btnSelectImage_Click;
            //
            // btnBatch
            //
            btnBatch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBatch.Enabled = false;
            btnBatch.Location = new Point(548, 58);
            btnBatch.Name = "btnBatch";
            btnBatch.Size = new Size(300, 40);
            btnBatch.TabIndex = 2;
            btnBatch.Text = "Klasördeki Tüm Resimleri Tahmin Et...";
            btnBatch.UseVisualStyleBackColor = true;
            btnBatch.Click += btnBatch_Click;
            //
            // lblPrediction
            //
            lblPrediction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPrediction.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPrediction.Location = new Point(548, 112);
            lblPrediction.Name = "lblPrediction";
            lblPrediction.Size = new Size(300, 32);
            lblPrediction.TabIndex = 3;
            lblPrediction.Text = "Tahmin: -";
            //
            // lblConfidence
            //
            lblConfidence.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblConfidence.Location = new Point(548, 147);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.Size = new Size(300, 23);
            lblConfidence.TabIndex = 4;
            lblConfidence.Text = "Güven: -";
            //
            // lblScores
            //
            lblScores.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblScores.AutoSize = true;
            lblScores.Location = new Point(548, 178);
            lblScores.Name = "lblScores";
            lblScores.Size = new Size(170, 15);
            lblScores.TabIndex = 5;
            lblScores.Text = "Tüm sınıfların olasılıkları:";
            //
            // listViewScores
            //
            listViewScores.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            listViewScores.Columns.AddRange(new ColumnHeader[] { colLabel, colProbability });
            listViewScores.FullRowSelect = true;
            listViewScores.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listViewScores.Location = new Point(548, 198);
            listViewScores.Name = "listViewScores";
            listViewScores.Size = new Size(300, 100);
            listViewScores.TabIndex = 6;
            listViewScores.UseCompatibleStateImageBehavior = false;
            listViewScores.View = View.Details;
            //
            // colLabel
            //
            colLabel.Text = "Sınıf";
            colLabel.Width = 170;
            //
            // colProbability
            //
            colProbability.Text = "Olasılık";
            colProbability.TextAlign = HorizontalAlignment.Right;
            colProbability.Width = 110;
            //
            // lblBatch
            //
            lblBatch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBatch.AutoSize = true;
            lblBatch.Location = new Point(548, 310);
            lblBatch.Name = "lblBatch";
            lblBatch.Size = new Size(205, 15);
            lblBatch.TabIndex = 7;
            lblBatch.Text = "Toplu sonuçlar (ayrıntı için satır seçin):";
            //
            // listViewBatch
            //
            listViewBatch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            listViewBatch.Columns.AddRange(new ColumnHeader[] { colBatchFile, colBatchPrediction, colBatchConfidence });
            listViewBatch.FullRowSelect = true;
            listViewBatch.HideSelection = false;
            listViewBatch.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listViewBatch.Location = new Point(548, 330);
            listViewBatch.MultiSelect = false;
            listViewBatch.Name = "listViewBatch";
            listViewBatch.Size = new Size(300, 190);
            listViewBatch.TabIndex = 8;
            listViewBatch.UseCompatibleStateImageBehavior = false;
            listViewBatch.View = View.Details;
            listViewBatch.SelectedIndexChanged += listViewBatch_SelectedIndexChanged;
            //
            // colBatchFile
            //
            colBatchFile.Text = "Dosya";
            colBatchFile.Width = 125;
            //
            // colBatchPrediction
            //
            colBatchPrediction.Text = "Tahmin";
            colBatchPrediction.Width = 80;
            //
            // colBatchConfidence
            //
            colBatchConfidence.Text = "Güven";
            colBatchConfidence.TextAlign = HorizontalAlignment.Right;
            colBatchConfidence.Width = 70;
            //
            // btnSaveCsv
            //
            btnSaveCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveCsv.Enabled = false;
            btnSaveCsv.Location = new Point(548, 526);
            btnSaveCsv.Name = "btnSaveCsv";
            btnSaveCsv.Size = new Size(300, 40);
            btnSaveCsv.TabIndex = 9;
            btnSaveCsv.Text = "Sonuçları CSV Olarak Kaydet...";
            btnSaveCsv.UseVisualStyleBackColor = true;
            btnSaveCsv.Click += btnSaveCsv_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 578);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(860, 22);
            statusStrip.TabIndex = 10;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(12, 17);
            lblStatus.Text = "-";
            //
            // openFileDialog
            //
            openFileDialog.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*";
            openFileDialog.Title = "Sınıflandırılacak resmi seçin";
            //
            // folderBrowserDialog
            //
            folderBrowserDialog.Description = "Tahmin edilecek resimlerin bulunduğu klasörü seçin (alt klasörler dahil)";
            folderBrowserDialog.UseDescriptionForTitle = true;
            //
            // saveFileDialog
            //
            saveFileDialog.DefaultExt = "csv";
            saveFileDialog.FileName = "tahminler.csv";
            saveFileDialog.Filter = "CSV dosyası|*.csv";
            saveFileDialog.Title = "Sonuçları kaydet";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 600);
            Controls.Add(statusStrip);
            Controls.Add(btnSaveCsv);
            Controls.Add(listViewBatch);
            Controls.Add(lblBatch);
            Controls.Add(listViewScores);
            Controls.Add(lblScores);
            Controls.Add(lblConfidence);
            Controls.Add(lblPrediction);
            Controls.Add(btnBatch);
            Controls.Add(btnSelectImage);
            Controls.Add(pictureBox);
            MinimumSize = new Size(760, 560);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çiçek Sınıflandırıcı - ML.NET";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox;
        private Button btnSelectImage;
        private Button btnBatch;
        private Label lblPrediction;
        private Label lblConfidence;
        private Label lblScores;
        private ListView listViewScores;
        private ColumnHeader colLabel;
        private ColumnHeader colProbability;
        private Label lblBatch;
        private ListView listViewBatch;
        private ColumnHeader colBatchFile;
        private ColumnHeader colBatchPrediction;
        private ColumnHeader colBatchConfidence;
        private Button btnSaveCsv;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private OpenFileDialog openFileDialog;
        private FolderBrowserDialog folderBrowserDialog;
        private SaveFileDialog saveFileDialog;
    }
}
