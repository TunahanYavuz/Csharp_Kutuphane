using Microsoft.Data.SqlClient;
using System.Data;
using Görsel_Programlama_Odev.Models;

namespace Görsel_Programlama_Odev.Forms
{
    public partial class AdminPanel : Form
    {
        private readonly DatabaseController db;

        public AdminPanel()
        {
            InitializeComponent();
            db = DatabaseController.Instance;
        }

        #region Book Management

        private void LoadBooks()
        {
            try
            {
                var books = db.GetBooks();
                dgvBooks.DataSource = books;
                dgvBooks.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar yüklenirken hata: " + ex.Message);
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            var addForm = new AddBookForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadBooks();
            }
        }

        private void btnEditBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kitap seçiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["ID"].Value);
            var book = db.GetBookById(bookId);

            if (book != null)
            {
                var editForm = new AddBookForm(book);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadBooks();
                }
            }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kitap seçiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["ID"].Value);
            string bookTitle = dgvBooks.SelectedRows[0].Cells["Kitap Adý"].Value?.ToString() ?? "";

            var result = MessageBox.Show($"'{bookTitle}' kitabýný silmek istediðinize emin misiniz?",
                "Kitap Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (db.DeleteBook(bookId))
                {
                    MessageBox.Show("Kitap baþarýyla silindi!", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                }
                else
                {
                    MessageBox.Show("Kitap silinemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefreshBooks_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        #endregion

        #region User Management

        private void LoadUsers()
        {
            try
            {
                UserRole? filter = null;
                if (cmbRoleFilter.SelectedIndex > 0)
                {
                    filter = (UserRole)(cmbRoleFilter.SelectedIndex - 1);
                }

                var users = db.GetAllUsers(filter);
                
                // Rol sütununu okunabilir hale getirmek için DataTable üzerinde iþlem yap
                if (!users.Columns.Contains("RolText"))
                {
                    users.Columns.Add("RolText", typeof(string));
                }
                
                foreach (DataRow row in users.Rows)
                {
                    if (row["Rol"] != DBNull.Value)
                    {
                        var role = (UserRole)Convert.ToInt32(row["Rol"]);
                        row["RolText"] = GetRoleText(role);
                    }
                }
                
                dgvUsers.DataSource = users;
                dgvUsers.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                
                // Orijinal Rol sütununu gizle
                if (dgvUsers.Columns.Contains("Rol"))
                    dgvUsers.Columns["Rol"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanýcýlar yüklenirken hata: " + ex.Message);
            }
        }

        private string GetRoleText(UserRole role)
        {
            return role switch
            {
                UserRole.Student => "Öðrenci",
                UserRole.Staff => "Personel",
                UserRole.Admin => "Yönetici",
                _ => "Bilinmiyor"
            };
        }

        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            var addForm = new AddUserForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kullanýcý seçiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["ID"].Value);
            string userName = $"{dgvUsers.SelectedRows[0].Cells["Ad"].Value} {dgvUsers.SelectedRows[0].Cells["Soyad"].Value}";

            using (var roleForm = new Form())
            {
                roleForm.Text = "Rol Deðiþtir";
                roleForm.Size = new Size(300, 150);
                roleForm.StartPosition = FormStartPosition.CenterParent;
                roleForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                roleForm.MaximizeBox = false;
                roleForm.MinimizeBox = false;

                var lblInfo = new Label { Text = $"{userName} için yeni rol:", Location = new Point(20, 20), AutoSize = true };
                var cmbRole = new ComboBox { Location = new Point(20, 50), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbRole.Items.AddRange(new object[] { "Öðrenci", "Personel", "Yönetici" });
                cmbRole.SelectedIndex = 0;

                var btnOk = new Button { Text = "Kaydet", Location = new Point(100, 85), DialogResult = DialogResult.OK };
                roleForm.Controls.AddRange(new Control[] { lblInfo, cmbRole, btnOk });
                roleForm.AcceptButton = btnOk;

                if (roleForm.ShowDialog() == DialogResult.OK)
                {
                    var newRole = (UserRole)cmbRole.SelectedIndex;
                    if (db.UpdateUserRole(userId, newRole))
                    {
                        MessageBox.Show("Rol baþarýyla güncellendi!", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                    }
                    else
                    {
                        MessageBox.Show("Rol güncellenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kullanýcý seçiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["ID"].Value);
            string userName = $"{dgvUsers.SelectedRows[0].Cells["Ad"].Value} {dgvUsers.SelectedRows[0].Cells["Soyad"].Value}";

            if (db.CurrentUser != null && db.CurrentUser.UserID == userId)
            {
                MessageBox.Show("Kendinizi silemezsiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"'{userName}' kullanýcýsýný silmek istediðinize emin misiniz?",
                "Kullanýcý Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (db.DeleteUser(userId))
                {
                    MessageBox.Show("Kullanýcý baþarýyla silindi!", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show("Kullanýcý silinemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnRefreshUsers_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        #endregion

        #region Reports

        private void LoadReports()
        {
            try
            {
                // En çok ödünç alýnan kitaplar
                var mostBorrowed = db.GetMostBorrowedBooks(10);
                dgvMostBorrowed.DataSource = mostBorrowed;
                dgvMostBorrowed.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                // Varsayýlan tarih aralýðý - son 30 gün
                dtpStartDate.Value = DateTime.Today.AddDays(-30);
                dtpEndDate.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Raporlar yüklenirken hata: " + ex.Message);
            }
        }

        private void btnLoadStatistics_Click(object sender, EventArgs e)
        {
            try
            {
                var stats = db.GetBorrowStatistics(dtpStartDate.Value, dtpEndDate.Value);
                dgvStatistics.DataSource = stats;
                dgvStatistics.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                // Özet hesapla
                int totalRequests = 0, totalDelivered = 0, totalReturned = 0;
                foreach (DataRow row in stats.Rows)
                {
                    totalRequests += Convert.ToInt32(row["Talep Sayýsý"]);
                    totalDelivered += Convert.ToInt32(row["Teslim Edilen"]);
                    totalReturned += Convert.ToInt32(row["Ýade Edilen"]);
                }

                lblStatSummary.Text = $"Toplam: {totalRequests} talep | {totalDelivered} teslim | {totalReturned} iade";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ýstatistikler yüklenirken hata: " + ex.Message);
            }
        }

        private void btnRefreshReports_Click(object sender, EventArgs e)
        {
            LoadReports();
        }

        #endregion

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabBooks)
                LoadBooks();
            else if (tabControl.SelectedTab == tabUsers)
                LoadUsers();
            else if (tabControl.SelectedTab == tabReports)
                LoadReports();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AdminPanel_Load(object sender, EventArgs e)
        {
            // Rol filtresi için combobox'ý doldur
            cmbRoleFilter.Items.Clear();
            cmbRoleFilter.Items.Add("Tümü");
            cmbRoleFilter.Items.Add("Öðrenci");
            cmbRoleFilter.Items.Add("Personel");
            cmbRoleFilter.Items.Add("Yönetici");
            cmbRoleFilter.SelectedIndex = 0;
            
            // Verileri yükle
            LoadBooks();
            LoadUsers();
            LoadReports();
        }
    }
}
