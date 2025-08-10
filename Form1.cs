using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogAnaliz_Izleme
{
    public partial class Form1 : Form
    {
        // Sayfalama ve kayıt listesi için değişkenler
        private int currentPage = 0;
        private const int pageSize = 100;
        private int totalRecords = 0;
        private List<EventLogEntry> filteredEntries = new List<EventLogEntry>();

        public Form1()
        {
            InitializeComponent();
            comboBoxLogType.SelectedIndex = 0;

            // Butonlara hover efekti ekle
            buttonFetch.MouseEnter += (s, e) => buttonFetch.BackColor = ControlPaint.Light(buttonFetch.BackColor, 0.2f);
            buttonFetch.MouseLeave += (s, e) => buttonFetch.BackColor = buttonFetch.BackColor;

            buttonNextPage.MouseEnter += (s, e) => buttonNextPage.BackColor = ControlPaint.Light(buttonNextPage.BackColor, 0.2f);
            buttonNextPage.MouseLeave += (s, e) => buttonNextPage.BackColor = buttonFetch.BackColor;

            buttonPrevPage.MouseEnter += (s, e) => buttonPrevPage.BackColor = ControlPaint.Light(buttonPrevPage.BackColor, 0.2f);
            buttonPrevPage.MouseLeave += (s, e) => buttonPrevPage.BackColor = buttonFetch.BackColor;

            // Renk butonları için border ve cursor ayarları
            foreach (var btn in new[] { buttonColorRed, buttonColorGreen, buttonColorPurple })
            {
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
                btn.Cursor = Cursors.Hand;
            }


            listViewLogs.OwnerDraw = true;
            listViewLogs.DrawColumnHeader += (s, e) => e.DrawDefault = true;
            listViewLogs.DrawItem += (s, e) => e.DrawDefault = true;
            listViewLogs.DrawSubItem += (s, e) => e.DrawDefault = true;
        }

        private async void buttonFetch_Click(object sender, EventArgs e)
        {
            buttonFetch.Enabled = false;
            labelLoading.Visible = true;
            progressBarLoading.Visible = true;
            listViewLogs.Items.Clear();
            currentPage = 0;

            string logType = comboBoxLogType.SelectedItem?.ToString() ?? "Application";
            DateTime start = dateTimePickerStart.Value.Date;
            DateTime end = dateTimePickerEnd.Value.Date.AddDays(1).AddSeconds(-1);
            string keyword = textBoxKeyword.Text.Trim().ToLower();
            if (keyword == "anahtar kelime...") keyword = "";

            // İlgili Event ID'ler
            List<int> eventIds = new List<int>();
            if (logType == "Security")
                eventIds.AddRange(new[] { 4625, 4624 }); // Başarısız ve başarılı girişler
            else if (logType == "Application")
                eventIds.Add(1000); // Uygulama hatası (örnek)

            try
            {
                filteredEntries = await Task.Run(() =>
                {
                    var result = new List<EventLogEntry>();
                    try
                    {
                        EventLog eventLog = new EventLog(logType);
                        int count = eventLog.Entries.Count;
                        for (int i = count - 1; i >= 0; i--)
                        {
                            var entry = eventLog.Entries[i];
                            if (entry.TimeGenerated < start || entry.TimeGenerated > end)
                                continue;

                            int eventId = entry.InstanceId > int.MaxValue
                                ? (int)(entry.InstanceId & 0xFFFF)
                                : (int)entry.InstanceId;

                            if (eventIds.Count > 0 && !eventIds.Contains(eventId))
                                continue;

                            // Anahtar kelime araması (gelişmiş)
                            if (!string.IsNullOrEmpty(keyword))
                            {
                                string allText = ((entry.Message ?? "") + " " + (entry.Source ?? "") + " " + (entry.UserName ?? "")).ToLower();
                                if (!allText.Contains(keyword))
                                    continue;
                            }

                            result.Add(entry);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Log okuma hatası: " + ex.Message);
                    }
                    return result;
                });

                if (filteredEntries.Count == 0)
                {
                    MessageBox.Show("Seçili filtrelerle kayıt bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                totalRecords = filteredEntries.Count;
                LoadPage();
            }
            finally
            {
                labelLoading.Visible = false;
                progressBarLoading.Visible = false;
                buttonFetch.Enabled = true;
            }
        }


        private Task<List<EventLogEntry>> GetFilteredEntriesAsync(string logType, DateTime start, DateTime end, string keyword)
        {
            return Task.Run(() =>
            {
                var result = new List<EventLogEntry>();
                try
                {
                    EventLog eventLog = new EventLog(logType);
                    int count = eventLog.Entries.Count;
                    for (int i = count - 1; i >= 0; i--)
                    {
                        var entry = eventLog.Entries[i];
                        if (entry.TimeGenerated < start || entry.TimeGenerated > end)
                            continue;
                        if (!string.IsNullOrEmpty(keyword) && !entry.Message.ToLower().Contains(keyword))
                            continue;
                        result.Add(entry);
                    }
                }
                catch { }
                return result;
            });
        }

        private void listViewLogs_DoubleClick(object sender, EventArgs e)
        {
            if (listViewLogs.SelectedItems.Count > 0)
            {
                var entry = listViewLogs.SelectedItems[0].Tag as EventLogEntry;
                if (entry != null)
                {
                    string details = $"Zaman: {entry.TimeGenerated}\n" +
                                     $"Event ID: {entry.InstanceId}\n" +
                                     $"Kaynak: {entry.Source}\n" +
                                     $"Kullanıcı: {entry.UserName}\n" +
                                     $"Tip: {entry.EntryType}\n" +
                                     $"Mesaj:\n{entry.Message}";
                    MessageBox.Show(details, "Log Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Anahtar kelime kutusu için placeholder davranışı
        private void textBoxKeyword_Enter(object sender, EventArgs e)
        {
            if (textBoxKeyword.Text == "Anahtar kelime...")
            {
                textBoxKeyword.Text = "";
                textBoxKeyword.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void textBoxKeyword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxKeyword.Text))
            {
                textBoxKeyword.Text = "Anahtar kelime...";
                textBoxKeyword.ForeColor = System.Drawing.Color.Gray;
            }
        }

        // Kullanıcı yazmaya başladığında placeholder'ı sil
        private void textBoxKeyword_TextChanged(object sender, EventArgs e)
        {
            if (textBoxKeyword.Text != "Anahtar kelime..." && textBoxKeyword.ForeColor == System.Drawing.Color.Gray)
            {
                textBoxKeyword.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }

        private void LoadPage()
        {
            listViewLogs.BeginUpdate();
            listViewLogs.Items.Clear();
            int startIdx = currentPage * pageSize;
            int endIdx = Math.Min(startIdx + pageSize, filteredEntries.Count);

            // Sütunları sadece bir kez ekle
            if (listViewLogs.Columns.Count == 0)
            {
                listViewLogs.Columns.Add("Zaman", 180);
                listViewLogs.Columns.Add("Mesaj", 700);
            }

            for (int i = startIdx; i < endIdx; i++)
            {
                var entry = filteredEntries[i];
                var item = new ListViewItem(entry.TimeGenerated.ToString("yyyy-MM-dd HH:mm:ss"));
                item.SubItems.Add(entry.Message.Length > 200 ? entry.Message.Substring(0, 200) + "..." : entry.Message);
                item.Tag = entry;
                if (i % 2 == 0)
                    item.BackColor = System.Drawing.Color.FromArgb(240, 244, 250);
                listViewLogs.Items.Add(item);
            }
            // Sütunları içeriğe göre otomatik genişlet
            for (int i = 0; i < listViewLogs.Columns.Count; i++)
                listViewLogs.Columns[i].Width = -2;
            listViewLogs.EndUpdate();
        }

        private void buttonNextPage_Click(object sender, EventArgs e)
        {
            if ((currentPage + 1) * pageSize < filteredEntries.Count)
            {
                currentPage++;
                LoadPage();
            }
        }

        private void buttonPrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 0)
            {
                currentPage--;
                LoadPage();
            }
        }

        private void buttonColorRed_Click(object sender, EventArgs e)
        {
            ChangeButtonColors(System.Drawing.Color.IndianRed);
            labelTitle.ForeColor = System.Drawing.Color.IndianRed;
        }

        private void buttonColorGreen_Click(object sender, EventArgs e)
        {
            ChangeButtonColors(System.Drawing.Color.MediumSeaGreen);
            labelTitle.ForeColor = System.Drawing.Color.MediumSeaGreen;
        }

        private void buttonColorPurple_Click(object sender, EventArgs e)
        {
            ChangeButtonColors(System.Drawing.Color.MediumPurple);
            labelTitle.ForeColor = System.Drawing.Color.MediumPurple;
        }

        private void ChangeButtonColors(System.Drawing.Color color)
        {
            buttonFetch.BackColor = color;
            buttonNextPage.BackColor = color;
            buttonPrevPage.BackColor = color;
            buttonFetch.ForeColor = System.Drawing.Color.White;
            buttonNextPage.ForeColor = System.Drawing.Color.White;
            buttonPrevPage.ForeColor = System.Drawing.Color.White;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // ... diğer tasarım kodların ...
            if (listViewLogs.Columns.Count == 0)
            {
                listViewLogs.Columns.Add("Zaman", 180);
                listViewLogs.Columns.Add("Mesaj", 700);
            }
        }

        private async void buttonExportExcel_Click(object sender, EventArgs e)
        {
            if (filteredEntries == null || filteredEntries.Count == 0)
            {
                MessageBox.Show("Aktarılacak kayıt yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Dosyası|*.xlsx";
                sfd.Title = "Excel'e Aktar";
                sfd.FileName = "Loglar.xlsx";
                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                // Paneli ortala
                panelExporting.Left = (this.ClientSize.Width - panelExporting.Width) / 2;
                panelExporting.Top = (this.ClientSize.Height - panelExporting.Height) / 2;
                panelExporting.Visible = true;
                panelExporting.BringToFront();
                await Task.Run(() =>
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("Loglar");
                        ws.Cell(1, 1).Value = "Zaman";
                        ws.Cell(1, 2).Value = "Mesaj";
                        for (int i = 0; i < filteredEntries.Count; i++)
                        {
                            ws.Cell(i + 2, 1).Value = filteredEntries[i].TimeGenerated.ToString("yyyy-MM-dd HH:mm:ss");
                            ws.Cell(i + 2, 2).Value = filteredEntries[i].Message;
                        }
                        ws.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }
                });
                panelExporting.Visible = false;
                MessageBox.Show("Excel'e aktarma tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            buttonSearch.Enabled = false;
            progressBarSearch.Visible = true;
            listViewLogs.Items.Clear();
            currentPage = 0;

            string logType = comboBoxLogType.SelectedItem?.ToString() ?? "Application";
            DateTime start = dateTimePickerStart.Value.Date;
            DateTime end = dateTimePickerEnd.Value.Date.AddDays(1).AddSeconds(-1);
            string keyword = textBoxKeyword.Text.Trim().ToLower();
            if (keyword == "anahtar kelime...") keyword = "";

            List<int> eventIds = new List<int>();
            if (logType == "Security")
                eventIds.AddRange(new[] { 4625, 4624 });
            else if (logType == "Application")
                eventIds.Add(1000);

            try
            {
                filteredEntries = await Task.Run(() =>
                {
                    var result = new List<EventLogEntry>();
                    try
                    {
                        EventLog eventLog = new EventLog(logType);
                        int count = eventLog.Entries.Count;
                        for (int i = count - 1; i >= 0; i--)
                        {
                            var entry = eventLog.Entries[i];
                            if (entry.TimeGenerated < start || entry.TimeGenerated > end)
                                continue;

                            int eventId = entry.InstanceId > int.MaxValue
                                ? (int)(entry.InstanceId & 0xFFFF)
                                : (int)entry.InstanceId;

                            if (eventIds.Count > 0 && !eventIds.Contains(eventId))
                                continue;

                            // Anahtar kelime araması (gelişmiş)
                            if (!string.IsNullOrEmpty(keyword))
                            {
                                string allText = ((entry.Message ?? "") + " " + (entry.Source ?? "") + " " + (entry.UserName ?? "")).ToLower();
                                if (!allText.Contains(keyword))
                                    continue;
                            }

                            result.Add(entry);
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowError("Log okuma hatası: " + ex.Message);
                    }
                    return result;
                });

                if (filteredEntries.Count == 0)
                {
                    MessageBox.Show("Seçili filtrelerle kayıt bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                totalRecords = filteredEntries.Count;
                LoadPage();
            }
            finally
            {
                progressBarSearch.Visible = false;
                buttonSearch.Enabled = true;
            }
        }

        // Genel hata mesajı göstermek için fonksiyon
        private void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Bir Hata Oluştu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private void panelExporting_Paint(object sender, PaintEventArgs e)
        {
            // Panel custom paint (kullanılmıyor)
        }
    }
}
