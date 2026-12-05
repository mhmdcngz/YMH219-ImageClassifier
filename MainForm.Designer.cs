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
            lblPrediction = new Label();
            lblConfidence = new Label();
            lblScores = new Label();
            listViewScores = new ListView();
            colLabel = new ColumnHeader();
            colProbability = new ColumnHeader();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            openFileDialog = new OpenFileDialog();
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
            pictureBox.Size = new Size(520, 470);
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
            // lblPrediction
            //
            lblPrediction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPrediction.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPrediction.Location = new Point(548, 70);
            lblPrediction.Name = "lblPrediction";
            lblPrediction.Size = new Size(300, 32);
            lblPrediction.TabIndex = 2;
            lblPrediction.Text = "Tahmin: -";
            //
            // lblConfidence
            //
            lblConfidence.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblConfidence.Location = new Point(548, 105);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.Size = new Size(300, 23);
            lblConfidence.TabIndex = 3;
            lblConfidence.Text = "Güven: -";
            //
            // lblScores
            //
            lblScores.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblScores.AutoSize = true;
            lblScores.Location = new Point(548, 140);
            lblScores.Name = "lblScores";
            lblScores.Size = new Size(170, 15);
            lblScores.TabIndex = 4;
            lblScores.Text = "Tüm sınıfların olasılıkları:";
            //
            // listViewScores
            //
            listViewScores.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            listViewScores.Columns.AddRange(new ColumnHeader[] { colLabel, colProbability });
            listViewScores.FullRowSelect = true;
            listViewScores.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listViewScores.Location = new Point(548, 163);
            listViewScores.Name = "listViewScores";
            listViewScores.Size = new Size(300, 140);
            listViewScores.TabIndex = 5;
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
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 498);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(860, 22);
            statusStrip.TabIndex = 6;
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
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 520);
            Controls.Add(statusStrip);
            Controls.Add(listViewScores);
            Controls.Add(lblScores);
            Controls.Add(lblConfidence);
            Controls.Add(lblPrediction);
            Controls.Add(btnSelectImage);
            Controls.Add(pictureBox);
            MinimumSize = new Size(700, 450);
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
        private Label lblPrediction;
        private Label lblConfidence;
        private Label lblScores;
        private ListView listViewScores;
        private ColumnHeader colLabel;
        private ColumnHeader colProbability;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private OpenFileDialog openFileDialog;
    }
}
