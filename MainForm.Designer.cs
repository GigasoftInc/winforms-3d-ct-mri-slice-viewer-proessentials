namespace HeadScanWinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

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
            mainPanel = new System.Windows.Forms.TableLayoutPanel();
            sidePanel = new System.Windows.Forms.TableLayoutPanel();
            surfaceLabel = new System.Windows.Forms.Label();
            surfacePanel = new System.Windows.Forms.FlowLayoutPanel();
            skinButton = new System.Windows.Forms.RadioButton();
            skullButton = new System.Windows.Forms.RadioButton();
            slicesLabel = new System.Windows.Forms.Label();
            slicesPanel = new System.Windows.Forms.FlowLayoutPanel();
            ctButton = new System.Windows.Forms.RadioButton();
            mriButton = new System.Windows.Forms.RadioButton();
            photoButton = new System.Windows.Forms.RadioButton();
            valuePanel = new System.Windows.Forms.TableLayoutPanel();
            paletteLabel = new System.Windows.Forms.Label();
            paletteBox = new System.Windows.Forms.ComboBox();
            levelLabel = new System.Windows.Forms.Label();
            levelSlider = new System.Windows.Forms.TrackBar();
            widthLabel = new System.Windows.Forms.Label();
            widthSlider = new System.Windows.Forms.TrackBar();
            valueNote = new System.Windows.Forms.Label();
            resetButton = new System.Windows.Forms.Button();
            helpButton = new System.Windows.Forms.Button();
            creditLabel = new System.Windows.Forms.Label();
            headChart = new Gigasoft.ProEssentials.Pe3do();
            chartPanel = new System.Windows.Forms.TableLayoutPanel();
            axialChart = new Gigasoft.ProEssentials.Pesgo();
            coronalChart = new Gigasoft.ProEssentials.Pesgo();
            sagittalChart = new Gigasoft.ProEssentials.Pesgo();
            barPanel = new System.Windows.Forms.TableLayoutPanel();
            axialLabel = new System.Windows.Forms.Label();
            axialBar = new System.Windows.Forms.HScrollBar();
            axialText = new System.Windows.Forms.Label();
            coronalLabel = new System.Windows.Forms.Label();
            coronalBar = new System.Windows.Forms.HScrollBar();
            coronalText = new System.Windows.Forms.Label();
            sagittalLabel = new System.Windows.Forms.Label();
            sagittalBar = new System.Windows.Forms.HScrollBar();
            sagittalText = new System.Windows.Forms.Label();
            mainPanel.SuspendLayout();
            sidePanel.SuspendLayout();
            surfacePanel.SuspendLayout();
            slicesPanel.SuspendLayout();
            valuePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)levelSlider).BeginInit();
            ((System.ComponentModel.ISupportInitialize)widthSlider).BeginInit();
            chartPanel.SuspendLayout();
            barPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.ColumnCount = 3;
            mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 69F));
            mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31F));
            mainPanel.Controls.Add(sidePanel, 0, 0);
            mainPanel.Controls.Add(headChart, 1, 0);
            mainPanel.Controls.Add(chartPanel, 2, 0);
            mainPanel.Controls.Add(barPanel, 1, 1);
            mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            mainPanel.Location = new System.Drawing.Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.RowCount = 2;
            mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            mainPanel.Size = new System.Drawing.Size(1484, 911);
            mainPanel.TabIndex = 0;
            // 
            // sidePanel
            // 
            sidePanel.ColumnCount = 1;
            sidePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            sidePanel.Controls.Add(surfaceLabel, 0, 0);
            sidePanel.Controls.Add(surfacePanel, 0, 1);
            sidePanel.Controls.Add(slicesLabel, 0, 2);
            sidePanel.Controls.Add(slicesPanel, 0, 3);
            sidePanel.Controls.Add(valuePanel, 0, 4);
            sidePanel.Controls.Add(resetButton, 0, 5);
            sidePanel.Controls.Add(helpButton, 0, 6);
            sidePanel.Controls.Add(creditLabel, 0, 7);
            sidePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            sidePanel.Location = new System.Drawing.Point(0, 0);
            sidePanel.Margin = new System.Windows.Forms.Padding(0);
            sidePanel.Name = "sidePanel";
            sidePanel.Padding = new System.Windows.Forms.Padding(12, 6, 10, 10);
            sidePanel.RowCount = 8;
            mainPanel.SetRowSpan(sidePanel, 2);
            sidePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            sidePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            sidePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            sidePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            sidePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            sidePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            sidePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            sidePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            sidePanel.Size = new System.Drawing.Size(180, 911);
            sidePanel.TabIndex = 0;
            // 
            // surfaceLabel
            // 
            surfaceLabel.AutoSize = true;
            surfaceLabel.ForeColor = System.Drawing.Color.FromArgb(159, 180, 196);
            surfaceLabel.Margin = new System.Windows.Forms.Padding(0, 14, 0, 2);
            surfaceLabel.Name = "surfaceLabel";
            surfaceLabel.TabIndex = 0;
            surfaceLabel.Text = "Surface";
            // 
            // surfacePanel
            // 
            surfacePanel.AutoSize = true;
            surfacePanel.Controls.Add(skinButton);
            surfacePanel.Controls.Add(skullButton);
            surfacePanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            surfacePanel.Margin = new System.Windows.Forms.Padding(0);
            surfacePanel.Name = "surfacePanel";
            surfacePanel.TabIndex = 1;
            // 
            // skinButton
            // 
            skinButton.AutoSize = true;
            skinButton.Checked = true;
            skinButton.Margin = new System.Windows.Forms.Padding(1);
            skinButton.Name = "skinButton";
            skinButton.TabIndex = 0;
            skinButton.TabStop = true;
            skinButton.Text = "Skin";
            skinButton.CheckedChanged += Surface_CheckedChanged;
            // 
            // skullButton
            // 
            skullButton.AutoSize = true;
            skullButton.Margin = new System.Windows.Forms.Padding(1);
            skullButton.Name = "skullButton";
            skullButton.TabIndex = 1;
            skullButton.Text = "Skull";
            skullButton.CheckedChanged += Surface_CheckedChanged;
            // 
            // slicesLabel
            // 
            slicesLabel.AutoSize = true;
            slicesLabel.ForeColor = System.Drawing.Color.FromArgb(159, 180, 196);
            slicesLabel.Margin = new System.Windows.Forms.Padding(0, 14, 0, 2);
            slicesLabel.Name = "slicesLabel";
            slicesLabel.TabIndex = 2;
            slicesLabel.Text = "Slices";
            // 
            // slicesPanel
            // 
            slicesPanel.AutoSize = true;
            slicesPanel.Controls.Add(ctButton);
            slicesPanel.Controls.Add(mriButton);
            slicesPanel.Controls.Add(photoButton);
            slicesPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            slicesPanel.Margin = new System.Windows.Forms.Padding(0);
            slicesPanel.Name = "slicesPanel";
            slicesPanel.TabIndex = 3;
            // 
            // ctButton
            // 
            ctButton.AutoSize = true;
            ctButton.Margin = new System.Windows.Forms.Padding(1);
            ctButton.Name = "ctButton";
            ctButton.TabIndex = 0;
            ctButton.Text = "CT";
            ctButton.CheckedChanged += Source_CheckedChanged;
            // 
            // mriButton
            // 
            mriButton.AutoSize = true;
            mriButton.Margin = new System.Windows.Forms.Padding(1);
            mriButton.Name = "mriButton";
            mriButton.TabIndex = 1;
            mriButton.Text = "MRI";
            mriButton.CheckedChanged += Source_CheckedChanged;
            // 
            // photoButton
            // 
            photoButton.AutoSize = true;
            photoButton.Checked = true;
            photoButton.Margin = new System.Windows.Forms.Padding(1);
            photoButton.Name = "photoButton";
            photoButton.TabIndex = 2;
            photoButton.TabStop = true;
            photoButton.Text = "Tissue photos";
            photoButton.CheckedChanged += Source_CheckedChanged;
            // 
            // valuePanel
            // 
            valuePanel.AutoSize = true;
            valuePanel.ColumnCount = 1;
            valuePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            valuePanel.Controls.Add(paletteLabel, 0, 0);
            valuePanel.Controls.Add(paletteBox, 0, 1);
            valuePanel.Controls.Add(levelLabel, 0, 2);
            valuePanel.Controls.Add(levelSlider, 0, 3);
            valuePanel.Controls.Add(widthLabel, 0, 4);
            valuePanel.Controls.Add(widthSlider, 0, 5);
            valuePanel.Controls.Add(valueNote, 0, 6);
            valuePanel.Dock = System.Windows.Forms.DockStyle.Top;
            valuePanel.Margin = new System.Windows.Forms.Padding(0);
            valuePanel.Name = "valuePanel";
            valuePanel.RowCount = 7;
            valuePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            valuePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            valuePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            valuePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            valuePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            valuePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            valuePanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            valuePanel.TabIndex = 4;
            // 
            // paletteLabel
            // 
            paletteLabel.AutoSize = true;
            paletteLabel.ForeColor = System.Drawing.Color.FromArgb(159, 180, 196);
            paletteLabel.Margin = new System.Windows.Forms.Padding(0, 14, 0, 4);
            paletteLabel.Name = "paletteLabel";
            paletteLabel.TabIndex = 0;
            paletteLabel.Text = "Palette";
            // 
            // paletteBox
            // 
            paletteBox.Dock = System.Windows.Forms.DockStyle.Top;
            paletteBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            paletteBox.Items.AddRange(new object[] { "Grey", "Bone", "Hot" });
            paletteBox.Margin = new System.Windows.Forms.Padding(0);
            paletteBox.Name = "paletteBox";
            paletteBox.TabIndex = 1;
            paletteBox.SelectedIndexChanged += PaletteBox_SelectedIndexChanged;
            // 
            // levelLabel
            // 
            levelLabel.AutoSize = true;
            levelLabel.ForeColor = System.Drawing.Color.FromArgb(159, 180, 196);
            levelLabel.Margin = new System.Windows.Forms.Padding(0, 14, 0, 4);
            levelLabel.Name = "levelLabel";
            levelLabel.TabIndex = 2;
            levelLabel.Text = "Window level";
            // 
            // levelSlider
            // 
            levelSlider.AutoSize = false;
            levelSlider.Dock = System.Windows.Forms.DockStyle.Top;
            levelSlider.LargeChange = 50;
            levelSlider.Margin = new System.Windows.Forms.Padding(0);
            levelSlider.Name = "levelSlider";
            levelSlider.Size = new System.Drawing.Size(158, 26);
            levelSlider.TabIndex = 3;
            levelSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            levelSlider.ValueChanged += Window_ValueChanged;
            // 
            // widthLabel
            // 
            widthLabel.AutoSize = true;
            widthLabel.ForeColor = System.Drawing.Color.FromArgb(159, 180, 196);
            widthLabel.Margin = new System.Windows.Forms.Padding(0, 14, 0, 4);
            widthLabel.Name = "widthLabel";
            widthLabel.TabIndex = 4;
            widthLabel.Text = "Window width";
            // 
            // widthSlider
            // 
            widthSlider.AutoSize = false;
            widthSlider.Dock = System.Windows.Forms.DockStyle.Top;
            widthSlider.LargeChange = 50;
            widthSlider.Margin = new System.Windows.Forms.Padding(0);
            widthSlider.Name = "widthSlider";
            widthSlider.Size = new System.Drawing.Size(158, 26);
            widthSlider.TabIndex = 5;
            widthSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            widthSlider.ValueChanged += Window_ValueChanged;
            // 
            // valueNote
            // 
            valueNote.Dock = System.Windows.Forms.DockStyle.Top;
            valueNote.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            valueNote.ForeColor = System.Drawing.Color.FromArgb(159, 180, 196);
            valueNote.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            valueNote.Name = "valueNote";
            valueNote.Size = new System.Drawing.Size(158, 62);
            valueNote.TabIndex = 6;
            // 
            // resetButton
            // 
            resetButton.BackColor = System.Drawing.Color.Gainsboro;
            resetButton.Dock = System.Windows.Forms.DockStyle.Top;
            resetButton.ForeColor = System.Drawing.Color.Black;
            resetButton.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            resetButton.Name = "resetButton";
            resetButton.Size = new System.Drawing.Size(158, 30);
            resetButton.TabIndex = 5;
            resetButton.Text = "Reset view";
            resetButton.UseVisualStyleBackColor = false;
            resetButton.Click += ResetButton_Click;
            // 
            // helpButton
            // 
            helpButton.BackColor = System.Drawing.Color.Gainsboro;
            helpButton.Dock = System.Windows.Forms.DockStyle.Top;
            helpButton.ForeColor = System.Drawing.Color.Black;
            helpButton.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            helpButton.Name = "helpButton";
            helpButton.Size = new System.Drawing.Size(158, 30);
            helpButton.TabIndex = 6;
            helpButton.Text = "Help ?";
            helpButton.UseVisualStyleBackColor = false;
            helpButton.Click += HelpButton_Click;
            // 
            // creditLabel
            // 
            creditLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            creditLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            creditLabel.ForeColor = System.Drawing.Color.FromArgb(159, 180, 196);
            creditLabel.Margin = new System.Windows.Forms.Padding(0);
            creditLabel.Name = "creditLabel";
            creditLabel.TabIndex = 7;
            creditLabel.Text = "Courtesy of the U.S. National Library of Medicine. Not for diagnostic use.";
            creditLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // headChart
            // 
            headChart.Dock = System.Windows.Forms.DockStyle.Fill;
            headChart.Margin = new System.Windows.Forms.Padding(0);
            headChart.Name = "headChart";
            headChart.TabIndex = 1;
            // 
            // chartPanel
            // 
            chartPanel.ColumnCount = 1;
            chartPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            chartPanel.Controls.Add(axialChart, 0, 0);
            chartPanel.Controls.Add(coronalChart, 0, 1);
            chartPanel.Controls.Add(sagittalChart, 0, 2);
            chartPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            chartPanel.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            chartPanel.Name = "chartPanel";
            chartPanel.RowCount = 3;
            chartPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            chartPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            chartPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            chartPanel.TabIndex = 2;
            // 
            // axialChart
            // 
            axialChart.Dock = System.Windows.Forms.DockStyle.Fill;
            axialChart.Margin = new System.Windows.Forms.Padding(0);
            axialChart.Name = "axialChart";
            axialChart.TabIndex = 0;
            axialChart.MouseWheel += Slice_MouseWheel;
            // 
            // coronalChart
            // 
            coronalChart.Dock = System.Windows.Forms.DockStyle.Fill;
            coronalChart.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            coronalChart.Name = "coronalChart";
            coronalChart.TabIndex = 1;
            coronalChart.MouseWheel += Slice_MouseWheel;
            // 
            // sagittalChart
            // 
            sagittalChart.Dock = System.Windows.Forms.DockStyle.Fill;
            sagittalChart.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            sagittalChart.Name = "sagittalChart";
            sagittalChart.TabIndex = 2;
            sagittalChart.MouseWheel += Slice_MouseWheel;
            // 
            // barPanel
            // 
            barPanel.ColumnCount = 3;
            mainPanel.SetColumnSpan(barPanel, 2);
            barPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            barPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            barPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            barPanel.Controls.Add(axialLabel, 0, 0);
            barPanel.Controls.Add(axialBar, 1, 0);
            barPanel.Controls.Add(axialText, 2, 0);
            barPanel.Controls.Add(coronalLabel, 0, 1);
            barPanel.Controls.Add(coronalBar, 1, 1);
            barPanel.Controls.Add(coronalText, 2, 1);
            barPanel.Controls.Add(sagittalLabel, 0, 2);
            barPanel.Controls.Add(sagittalBar, 1, 2);
            barPanel.Controls.Add(sagittalText, 2, 2);
            barPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            barPanel.Margin = new System.Windows.Forms.Padding(4, 8, 12, 10);
            barPanel.Name = "barPanel";
            barPanel.RowCount = 3;
            barPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            barPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            barPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            barPanel.TabIndex = 3;
            // 
            // axialLabel
            // 
            axialLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            axialLabel.ForeColor = System.Drawing.Color.FromArgb(64, 224, 112);
            axialLabel.Margin = new System.Windows.Forms.Padding(0);
            axialLabel.Name = "axialLabel";
            axialLabel.TabIndex = 0;
            axialLabel.Text = "Axial";
            axialLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // axialBar
            // 
            axialBar.Dock = System.Windows.Forms.DockStyle.Fill;
            axialBar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            axialBar.Name = "axialBar";
            axialBar.TabIndex = 1;
            axialBar.ValueChanged += AxialBar_ValueChanged;
            // 
            // axialText
            // 
            axialText.Dock = System.Windows.Forms.DockStyle.Fill;
            axialText.Margin = new System.Windows.Forms.Padding(0);
            axialText.Name = "axialText";
            axialText.TabIndex = 2;
            axialText.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // coronalLabel
            // 
            coronalLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            coronalLabel.ForeColor = System.Drawing.Color.FromArgb(80, 176, 255);
            coronalLabel.Margin = new System.Windows.Forms.Padding(0);
            coronalLabel.Name = "coronalLabel";
            coronalLabel.TabIndex = 3;
            coronalLabel.Text = "Coronal";
            coronalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // coronalBar
            // 
            coronalBar.Dock = System.Windows.Forms.DockStyle.Fill;
            coronalBar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            coronalBar.Name = "coronalBar";
            coronalBar.TabIndex = 4;
            coronalBar.ValueChanged += SideBar_ValueChanged;
            // 
            // coronalText
            // 
            coronalText.Dock = System.Windows.Forms.DockStyle.Fill;
            coronalText.Margin = new System.Windows.Forms.Padding(0);
            coronalText.Name = "coronalText";
            coronalText.TabIndex = 5;
            coronalText.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // sagittalLabel
            // 
            sagittalLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            sagittalLabel.ForeColor = System.Drawing.Color.FromArgb(255, 192, 64);
            sagittalLabel.Margin = new System.Windows.Forms.Padding(0);
            sagittalLabel.Name = "sagittalLabel";
            sagittalLabel.TabIndex = 6;
            sagittalLabel.Text = "Sagittal";
            sagittalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sagittalBar
            // 
            sagittalBar.Dock = System.Windows.Forms.DockStyle.Fill;
            sagittalBar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            sagittalBar.Name = "sagittalBar";
            sagittalBar.TabIndex = 7;
            sagittalBar.ValueChanged += SideBar_ValueChanged;
            // 
            // sagittalText
            // 
            sagittalText.Dock = System.Windows.Forms.DockStyle.Fill;
            sagittalText.Margin = new System.Windows.Forms.Padding(0);
            sagittalText.Name = "sagittalText";
            sagittalText.TabIndex = 8;
            sagittalText.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(16, 20, 24);
            ClientSize = new System.Drawing.Size(1484, 911);
            Controls.Add(mainPanel);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            ForeColor = System.Drawing.Color.White;
            MinimumSize = new System.Drawing.Size(900, 600);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "3D CT - MRI Medical Image Viewer - ProEssentials v11";
            Load += MainForm_Load;
            mainPanel.ResumeLayout(false);
            sidePanel.ResumeLayout(false);
            sidePanel.PerformLayout();
            surfacePanel.ResumeLayout(false);
            surfacePanel.PerformLayout();
            slicesPanel.ResumeLayout(false);
            slicesPanel.PerformLayout();
            valuePanel.ResumeLayout(false);
            valuePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)levelSlider).EndInit();
            ((System.ComponentModel.ISupportInitialize)widthSlider).EndInit();
            chartPanel.ResumeLayout(false);
            barPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainPanel;
        private System.Windows.Forms.TableLayoutPanel sidePanel;
        private System.Windows.Forms.Label surfaceLabel;
        private System.Windows.Forms.FlowLayoutPanel surfacePanel;
        private System.Windows.Forms.RadioButton skinButton;
        private System.Windows.Forms.RadioButton skullButton;
        private System.Windows.Forms.Label slicesLabel;
        private System.Windows.Forms.FlowLayoutPanel slicesPanel;
        private System.Windows.Forms.RadioButton ctButton;
        private System.Windows.Forms.RadioButton mriButton;
        private System.Windows.Forms.RadioButton photoButton;
        private System.Windows.Forms.TableLayoutPanel valuePanel;
        private System.Windows.Forms.Label paletteLabel;
        private System.Windows.Forms.ComboBox paletteBox;
        private System.Windows.Forms.Label levelLabel;
        private System.Windows.Forms.TrackBar levelSlider;
        private System.Windows.Forms.Label widthLabel;
        private System.Windows.Forms.TrackBar widthSlider;
        private System.Windows.Forms.Label valueNote;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Button helpButton;
        private System.Windows.Forms.Label creditLabel;
        private Gigasoft.ProEssentials.Pe3do headChart;
        private System.Windows.Forms.TableLayoutPanel chartPanel;
        private Gigasoft.ProEssentials.Pesgo axialChart;
        private Gigasoft.ProEssentials.Pesgo coronalChart;
        private Gigasoft.ProEssentials.Pesgo sagittalChart;
        private System.Windows.Forms.TableLayoutPanel barPanel;
        private System.Windows.Forms.Label axialLabel;
        private System.Windows.Forms.HScrollBar axialBar;
        private System.Windows.Forms.Label axialText;
        private System.Windows.Forms.Label coronalLabel;
        private System.Windows.Forms.HScrollBar coronalBar;
        private System.Windows.Forms.Label coronalText;
        private System.Windows.Forms.Label sagittalLabel;
        private System.Windows.Forms.HScrollBar sagittalBar;
        private System.Windows.Forms.Label sagittalText;
    }
}
