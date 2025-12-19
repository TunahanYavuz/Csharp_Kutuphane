using Microsoft.Data.SqlClient;
using System.Data;
using Görsel_Programlama_Odev.Models;

namespace Görsel_Programlama_Odev.Forms
{
    public partial class StudentPanel : Form
    {
        private readonly DatabaseController db;

        public StudentPanel()
        {
            InitializeComponent();
            db = DatabaseController.Instance;
            LoadCategories();
            LoadBooks();
        }

        private void LoadCategories()
        {
            try
            {
                var categories = db.GetCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadBooks()
        {
            try
            {
                string? search = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text;
                int? categoryId = cmbCategory.SelectedValue as int?;
                
                int? year = null;
                if (!string.IsNullOrWhiteSpace(txtYear.Text) && int.TryParse(txtYear.Text, out int y))
                    year = y;

                var books = db.GetBooks(search, categoryId, null, year);
                dgvBooks.DataSource = books;
                dgvBooks.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                
                if (dgvBooks.Columns.Contains("ID"))
                    dgvBooks.Columns["ID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadMyBorrows()
        {
            try
            {
                if (db.CurrentUser == null) return;
                
                var borrows = db.GetBorrowRequestsByUser(db.CurrentUser.UserID);
                
                // Status sütununu okunabilir hale getirmek için DataTable üzerinde iþlem yap
                if (!borrows.Columns.Contains("Durum"))
                {
                    borrows.Columns.Add("Durum", typeof(string));
                }
                
                foreach (DataRow row in borrows.Rows)
                {
                    if (row["Status"] != DBNull.Value)
                    {
                        var status = (BorrowStatus)Convert.ToInt32(row["Status"]);
                        row["Durum"] = GetStatusText(status);
                    }
                }
                
                dgvMyBorrows.DataSource = borrows;
                dgvMyBorrows.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                
                // Orijinal Status sütununu ve BorrowID'yi gizle
                if (dgvMyBorrows.Columns.Contains("Status"))
                    dgvMyBorrows.Columns["Status"].Visible = false;
                if (dgvMyBorrows.Columns.Contains("BorrowID"))
                    dgvMyBorrows.Columns["BorrowID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödünç listesi yüklenirken hata: " + ex.Message);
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtYear.Clear();
            cmbCategory.SelectedIndex = -1;
            LoadBooks();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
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
                var detailForm = new BookDetailForm(book);
                detailForm.ShowDialog();
            }
        }

        private void btnBorrowRequest_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kitap seçiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (db.CurrentUser == null)
            {
                MessageBox.Show("Oturum hatasý!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["ID"].Value);
            int stock = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["Stok"].Value);

            if (stock <= 0)
            {
                MessageBox.Show("Bu kitap þu an stokta bulunmamaktadýr!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Bu kitap için ödünç talebi göndermek istiyor musunuz?", 
                "Ödünç Talebi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (db.CreateBorrowRequest(db.CurrentUser.UserID, bookId))
                {
                    MessageBox.Show("Ödünç talebiniz baþarýyla gönderildi!", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMyBorrows();
                }
                else
                {
                    MessageBox.Show("Talep gönderilemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabMyBorrows)
            {
                LoadMyBorrows();
            }
        }

        private void btnRefreshBorrows_Click(object sender, EventArgs e)
        {
            LoadMyBorrows();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadBooks();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
