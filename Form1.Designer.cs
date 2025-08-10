namespace LogAnaliz_Izleme
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.listViewLogs = new System.Windows.Forms.ListView();
            this.comboBoxLogType = new System.Windows.Forms.ComboBox();
            this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.textBoxKeyword = new System.Windows.Forms.TextBox();
            this.buttonFetch = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.buttonNextPage = new System.Windows.Forms.Button();
            this.buttonPrevPage = new System.Windows.Forms.Button();
            this.labelLoading = new System.Windows.Forms.Label();
            this.buttonColorRed = new System.Windows.Forms.Button();
            this.buttonColorGreen = new System.Windows.Forms.Button();
            this.buttonColorPurple = new System.Windows.Forms.Button();
            this.panelTitleLine = new System.Windows.Forms.Panel();
            this.progressBarLoading = new System.Windows.Forms.ProgressBar();
            this.buttonExportExcel = new System.Windows.Forms.Button();
            this.panelExporting = new System.Windows.Forms.Panel();
            this.labelExporting = new System.Windows.Forms.Label();
            this.progressBarExporting = new System.Windows.Forms.ProgressBar();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.progressBarSearch = new System.Windows.Forms.ProgressBar();
            this.panelExporting.SuspendLayout();
            this.SuspendLayout();
            // 
            // listViewLogs
            // 
            this.listViewLogs.BackColor = System.Drawing.Color.White;
            this.listViewLogs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewLogs.ForeColor = System.Drawing.Color.Black;
            this.listViewLogs.FullRowSelect = true;
            this.listViewLogs.GridLines = true;
            this.listViewLogs.HideSelection = false;
            this.listViewLogs.Location = new System.Drawing.Point(20, 114);
            this.listViewLogs.Name = "listViewLogs";
            this.listViewLogs.Size = new System.Drawing.Size(900, 400);
            this.listViewLogs.TabIndex = 0;
            this.listViewLogs.UseCompatibleStateImageBehavior = false;
            this.listViewLogs.View = System.Windows.Forms.View.Details;
            // 
            // comboBoxLogType
            // 
            this.comboBoxLogType.BackColor = System.Drawing.Color.White;
            this.comboBoxLogType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxLogType.ForeColor = System.Drawing.Color.Black;
            this.comboBoxLogType.Items.AddRange(new object[] {
            "Application",
            "System",
            "Security"});
            this.comboBoxLogType.Location = new System.Drawing.Point(20, 20);
            this.comboBoxLogType.Name = "comboBoxLogType";
            this.comboBoxLogType.Size = new System.Drawing.Size(140, 27);
            this.comboBoxLogType.TabIndex = 1;
            // 
            // dateTimePickerStart
            // 
            this.dateTimePickerStart.Location = new System.Drawing.Point(180, 20);
            this.dateTimePickerStart.Name = "dateTimePickerStart";
            this.dateTimePickerStart.Size = new System.Drawing.Size(200, 30);
            this.dateTimePickerStart.TabIndex = 2;
            // 
            // dateTimePickerEnd
            // 
            this.dateTimePickerEnd.Location = new System.Drawing.Point(400, 20);
            this.dateTimePickerEnd.Name = "dateTimePickerEnd";
            this.dateTimePickerEnd.Size = new System.Drawing.Size(200, 30);
            this.dateTimePickerEnd.TabIndex = 3;
            // 
            // textBoxKeyword
            // 
            this.textBoxKeyword.BackColor = System.Drawing.Color.White;
            this.textBoxKeyword.ForeColor = System.Drawing.Color.Gray;
            this.textBoxKeyword.Location = new System.Drawing.Point(620, 20);
            this.textBoxKeyword.Name = "textBoxKeyword";
            this.textBoxKeyword.Size = new System.Drawing.Size(180, 30);
            this.textBoxKeyword.TabIndex = 4;
            this.textBoxKeyword.Text = "Anahtar kelime...";
            this.textBoxKeyword.TextChanged += new System.EventHandler(this.textBoxKeyword_TextChanged);
            this.textBoxKeyword.Enter += new System.EventHandler(this.textBoxKeyword_Enter);
            this.textBoxKeyword.Leave += new System.EventHandler(this.textBoxKeyword_Leave);
            // 
            // buttonFetch
            // 
            this.buttonFetch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.buttonFetch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonFetch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonFetch.ForeColor = System.Drawing.Color.White;
            this.buttonFetch.Location = new System.Drawing.Point(820, 17);
            this.buttonFetch.Name = "buttonFetch";
            this.buttonFetch.Size = new System.Drawing.Size(100, 54);
            this.buttonFetch.TabIndex = 5;
            this.buttonFetch.Text = "Logları Getir";
            this.buttonFetch.UseVisualStyleBackColor = false;
            this.buttonFetch.Click += new System.EventHandler(this.buttonFetch_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.labelTitle.Location = new System.Drawing.Point(20, 65);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(315, 35);
            this.labelTitle.TabIndex = 6;
            this.labelTitle.Text = "Windows Log İzleyici";
            this.labelTitle.Click += new System.EventHandler(this.labelTitle_Click);
            // 
            // buttonNextPage
            // 
            this.buttonNextPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.buttonNextPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonNextPage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonNextPage.ForeColor = System.Drawing.Color.White;
            this.buttonNextPage.Location = new System.Drawing.Point(820, 520);
            this.buttonNextPage.Name = "buttonNextPage";
            this.buttonNextPage.Size = new System.Drawing.Size(100, 35);
            this.buttonNextPage.TabIndex = 7;
            this.buttonNextPage.Text = "Sonraki";
            this.buttonNextPage.UseVisualStyleBackColor = false;
            this.buttonNextPage.Click += new System.EventHandler(this.buttonNextPage_Click);
            // 
            // buttonPrevPage
            // 
            this.buttonPrevPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.buttonPrevPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonPrevPage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonPrevPage.ForeColor = System.Drawing.Color.White;
            this.buttonPrevPage.Location = new System.Drawing.Point(700, 520);
            this.buttonPrevPage.Name = "buttonPrevPage";
            this.buttonPrevPage.Size = new System.Drawing.Size(100, 35);
            this.buttonPrevPage.TabIndex = 8;
            this.buttonPrevPage.Text = "Önceki";
            this.buttonPrevPage.UseVisualStyleBackColor = false;
            this.buttonPrevPage.Click += new System.EventHandler(this.buttonPrevPage_Click);
            // 
            // labelLoading
            // 
            this.labelLoading.AutoSize = true;
            this.labelLoading.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelLoading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.labelLoading.Location = new System.Drawing.Point(400, 300);
            this.labelLoading.Name = "labelLoading";
            this.labelLoading.Size = new System.Drawing.Size(127, 24);
            this.labelLoading.TabIndex = 9;
            this.labelLoading.Text = "Yükleniyor...";
            this.labelLoading.Visible = false;
            // 
            // buttonColorRed
            // 
            this.buttonColorRed.BackColor = System.Drawing.Color.IndianRed;
            this.buttonColorRed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonColorRed.Location = new System.Drawing.Point(20, 520);
            this.buttonColorRed.Name = "buttonColorRed";
            this.buttonColorRed.Size = new System.Drawing.Size(40, 35);
            this.buttonColorRed.TabIndex = 10;
            this.buttonColorRed.UseVisualStyleBackColor = false;
            this.buttonColorRed.Click += new System.EventHandler(this.buttonColorRed_Click);
            // 
            // buttonColorGreen
            // 
            this.buttonColorGreen.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonColorGreen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonColorGreen.Location = new System.Drawing.Point(70, 520);
            this.buttonColorGreen.Name = "buttonColorGreen";
            this.buttonColorGreen.Size = new System.Drawing.Size(40, 35);
            this.buttonColorGreen.TabIndex = 11;
            this.buttonColorGreen.UseVisualStyleBackColor = false;
            this.buttonColorGreen.Click += new System.EventHandler(this.buttonColorGreen_Click);
            // 
            // buttonColorPurple
            // 
            this.buttonColorPurple.BackColor = System.Drawing.Color.MediumPurple;
            this.buttonColorPurple.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonColorPurple.Location = new System.Drawing.Point(120, 520);
            this.buttonColorPurple.Name = "buttonColorPurple";
            this.buttonColorPurple.Size = new System.Drawing.Size(40, 35);
            this.buttonColorPurple.TabIndex = 12;
            this.buttonColorPurple.UseVisualStyleBackColor = false;
            this.buttonColorPurple.Click += new System.EventHandler(this.buttonColorPurple_Click);
            // 
            // panelTitleLine
            // 
            this.panelTitleLine.BackColor = System.Drawing.Color.LightGray;
            this.panelTitleLine.Location = new System.Drawing.Point(20, 105);
            this.panelTitleLine.Name = "panelTitleLine";
            this.panelTitleLine.Size = new System.Drawing.Size(900, 1);
            this.panelTitleLine.TabIndex = 14;
            // 
            // progressBarLoading
            // 
            this.progressBarLoading.Location = new System.Drawing.Point(400, 330);
            this.progressBarLoading.Name = "progressBarLoading";
            this.progressBarLoading.Size = new System.Drawing.Size(150, 10);
            this.progressBarLoading.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBarLoading.TabIndex = 15;
            this.progressBarLoading.Visible = false;
            // 
            // buttonExportExcel
            // 
            this.buttonExportExcel.BackColor = System.Drawing.Color.Goldenrod;
            this.buttonExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExportExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonExportExcel.ForeColor = System.Drawing.Color.White;
            this.buttonExportExcel.Location = new System.Drawing.Point(820, 75);
            this.buttonExportExcel.Name = "buttonExportExcel";
            this.buttonExportExcel.Size = new System.Drawing.Size(100, 30);
            this.buttonExportExcel.TabIndex = 14;
            this.buttonExportExcel.Text = "Dışa Aktar";
            this.buttonExportExcel.UseVisualStyleBackColor = false;
            this.buttonExportExcel.Click += new System.EventHandler(this.buttonExportExcel_Click);
            // 
            // panelExporting
            // 
            this.panelExporting.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelExporting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelExporting.Controls.Add(this.labelExporting);
            this.panelExporting.Controls.Add(this.progressBarExporting);
            this.panelExporting.Location = new System.Drawing.Point(365, 250);
            this.panelExporting.Name = "panelExporting";
            this.panelExporting.Size = new System.Drawing.Size(220, 80);
            this.panelExporting.TabIndex = 16;
            this.panelExporting.Visible = false;
            // 
            // labelExporting
            // 
            this.labelExporting.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelExporting.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelExporting.ForeColor = System.Drawing.Color.DodgerBlue;
            this.labelExporting.Location = new System.Drawing.Point(0, 0);
            this.labelExporting.Name = "labelExporting";
            this.labelExporting.Size = new System.Drawing.Size(218, 40);
            this.labelExporting.TabIndex = 0;
            this.labelExporting.Text = "Excel\'e aktarılıyor...";
            this.labelExporting.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // progressBarExporting
            // 
            this.progressBarExporting.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBarExporting.ForeColor = System.Drawing.Color.DodgerBlue;
            this.progressBarExporting.Location = new System.Drawing.Point(0, 63);
            this.progressBarExporting.MarqueeAnimationSpeed = 30;
            this.progressBarExporting.Name = "progressBarExporting";
            this.progressBarExporting.Size = new System.Drawing.Size(218, 15);
            this.progressBarExporting.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBarExporting.TabIndex = 1;
            // 
            // buttonSearch
            // 
            this.buttonSearch.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.buttonSearch.ForeColor = System.Drawing.Color.White;
            this.buttonSearch.Location = new System.Drawing.Point(675, 65);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(70, 30);
            this.buttonSearch.TabIndex = 15;
            this.buttonSearch.Text = "Ara";
            this.buttonSearch.UseVisualStyleBackColor = false;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // progressBarSearch
            // 
            this.progressBarSearch.Location = new System.Drawing.Point(620, 51);
            this.progressBarSearch.Name = "progressBarSearch";
            this.progressBarSearch.Size = new System.Drawing.Size(180, 8);
            this.progressBarSearch.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBarSearch.TabIndex = 17;
            this.progressBarSearch.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(950, 580);
            this.Controls.Add(this.progressBarSearch);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.panelExporting);
            this.Controls.Add(this.buttonExportExcel);
            this.Controls.Add(this.progressBarLoading);
            this.Controls.Add(this.panelTitleLine);
            this.Controls.Add(this.buttonColorPurple);
            this.Controls.Add(this.buttonColorGreen);
            this.Controls.Add(this.buttonColorRed);
            this.Controls.Add(this.labelLoading);
            this.Controls.Add(this.buttonPrevPage);
            this.Controls.Add(this.buttonNextPage);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.listViewLogs);
            this.Controls.Add(this.comboBoxLogType);
            this.Controls.Add(this.dateTimePickerStart);
            this.Controls.Add(this.dateTimePickerEnd);
            this.Controls.Add(this.textBoxKeyword);
            this.Controls.Add(this.buttonFetch);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form1";
            this.Text = "Windows Log İzleyici";
            this.panelExporting.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listViewLogs;
        private System.Windows.Forms.ComboBox comboBoxLogType;
        private System.Windows.Forms.DateTimePicker dateTimePickerStart;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.TextBox textBoxKeyword;
        private System.Windows.Forms.Button buttonFetch;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Button buttonNextPage;
        private System.Windows.Forms.Button buttonPrevPage;
        private System.Windows.Forms.Label labelLoading;
        private System.Windows.Forms.Button buttonColorRed;
        private System.Windows.Forms.Button buttonColorGreen;
        private System.Windows.Forms.Button buttonColorPurple;
        private System.Windows.Forms.Panel panelTitleLine;
        private System.Windows.Forms.ProgressBar progressBarLoading;
        private System.Windows.Forms.Button buttonExportExcel;
        private System.Windows.Forms.Panel panelExporting;
        private System.Windows.Forms.Label labelExporting;
        private System.Windows.Forms.ProgressBar progressBarExporting;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.ProgressBar progressBarSearch;
    }
}

