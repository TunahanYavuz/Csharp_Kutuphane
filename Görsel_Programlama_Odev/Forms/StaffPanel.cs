using Microsoft.Data.SqlClient;
using System.Data;
using Görsel_Programlama_Odev.Models;

namespace Görsel_Programlama_Odev.Forms
{
    public partial class StaffPanel : Form
    {
        private readonly DatabaseController db;

        public StaffPanel()
        {
            InitializeComponent();
            db = DatabaseController.Instance;
            LoadStatusFilter();
            LoadBorrowRequests();
            LoadDailySummary();
        }

        private void LoadStatusFilter()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("Tümü");
            cmbStatusFilter.Items.Add("Beklemede");
            cmbStatusFilter.Items.Add("Onaylandý");
            cmbStatusFilter.Items.Add("Teslim Edildi");
            cmbStatusFilter.Items.Add("Ýade Edildi");
            cmbStatusFilter.Items.Add("Gecikmiþ");
            cmbStatusFilter.SelectedIndex = 0;
        }

        private void LoadBorrowRequests()
        {
            try
            {
                BorrowStatus? filter = null;
                if (cmbStatusFilter.SelectedIndex > 0)
                {
                    filter = (BorrowStatus)(cmbStatusFilter.SelectedIndex - 1);
                }

                var requests = db.GetAllBorrowRequests(filter);
                
                // Status sütununu okunabilir hale getirmek için DataTable üzerinde iþlem yap
                if (!requests.Columns.Contains("DurumText"))
                {
                    requests.Columns.Add("DurumText", typeof(string));
                }
                
                foreach (DataRow row in requests.Rows)
                {
                    if (row["Durum"] != DBNull.Value)
                    {
                        var status = (BorrowStatus)Convert.ToInt32(row["Durum"]);
                        row["DurumText"] = GetStatusText(status);
                    }
                }
                
                dgvRequests.DataSource = requests;
                dgvRequests.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                
                // Orijinal Durum sütununu gizle
                if (dgvRequests.Columns.Contains("Durum"))
                    dgvRequests.Columns["Durum"].Visible = false;

                lblRequestCount.Text = $"Toplam: {requests.Rows.Count} talep";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Talepler yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadDailySummary()
        {
            try
            {
                var summary = db.GetDailySummary(DateTime.Today);
                if (summary.Rows.Count > 0)
                {
                    lblDeliveredToday.Text = $"Bugün Verilen: {summary.Rows[0]["Verilen Kitap"]}";
                    lblReturnedToday.Text = $"Bugün Ýade: {summary.Rows[0]["Ýade Edilen"]}";
                    lblOverdue.Text = $"Geciken: {summary.Rows[0]["Geciken"]}";
                }

                // Geciken kitaplar listesi
                var overdue = db.GetOverdueBooks();
                dgvOverdue.DataSource = overdue;
                dgvOverdue.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Günlük özet yüklenirken hata: " + ex.Message);
            }
        }

        private string GetStatusText(BorrowStatus status)
        {
            return status switch
            {
                BorrowStatus.Pending => "Beklemede",
                BorrowStatus.Approved => "Onaylandý",
                BorrowStatus.Delivered => "Teslim Edildi",
                BorrowStatus.Returned => "Ýade Edildi",
                BorrowStatus.Overdue => "Gecikmiþ",
                _ => "Bilinmiyor"
            };
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBorrowRequests();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBorrowRequests();
            LoadDailySummary();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            UpdateSelectedRequestStatus(BorrowStatus.Approved);
        }

        private void btnDeliver_Click(object sender, EventArgs e)
        {
            UpdateSelectedRequestStatus(BorrowStatus.Delivered);
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            UpdateSelectedRequestStatus(BorrowStatus.Returned);
        }

        private void UpdateSelectedRequestStatus(BorrowStatus newStatus)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir talep seçiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int borrowId = Convert.ToInt32(dgvRequests.SelectedRows[0].Cells["ID"].Value);
            string statusText = GetStatusText(newStatus);

            var result = MessageBox.Show($"Talep durumunu '{statusText}' olarak güncellemek istiyor musunuz?",
                "Durum Güncelleme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DateTime? dueDate = null;
                if (newStatus == BorrowStatus.Delivered)
                {
                    dueDate = DateTime.Now.AddDays(14); // 14 gün iade süresi
                }

                if (db.UpdateBorrowStatus(borrowId, newStatus, dueDate))
                {
                    MessageBox.Show("Durum baþarýyla güncellendi!", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBorrowRequests();
                    LoadDailySummary();
                }
                else
                {
                    MessageBox.Show("Durum güncellenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabDailySummary)
            {
                LoadDailySummary();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
