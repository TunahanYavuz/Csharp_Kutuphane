using Görsel_Programlama_Odev.Models;

namespace Görsel_Programlama_Odev.Forms
{
    public partial class AddBookForm : Form
    {
        private readonly DatabaseController db;
        private readonly Book? editingBook;
        private readonly bool isEditMode;

        public AddBookForm(Book? bookToEdit = null)
        {
            InitializeComponent();
            db = DatabaseController.Instance;
            editingBook = bookToEdit;
            isEditMode = bookToEdit != null;

            LoadDropdowns();

            if (isEditMode && editingBook != null)
            {
                this.Text = "Kitap Düzenle";
                lblTitle.Text = "Kitap Düzenle";
                LoadBookData();
            }
        }

        private void LoadDropdowns()
        {
            try
            {
                // Kategoriler
                var categories = db.GetCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.SelectedIndex = -1;

                // Yazarlar
                var authors = db.GetAuthors();
                cmbAuthor.DataSource = authors;
                cmbAuthor.DisplayMember = "AuthorName";
                cmbAuthor.ValueMember = "AuthorID";
                cmbAuthor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadBookData()
        {
            if (editingBook == null) return;

            txtTitle.Text = editingBook.Title;
            txtYear.Text = editingBook.PublicationYear.ToString();
            txtStock.Text = editingBook.TotalStock.ToString();
            txtShelf.Text = editingBook.ShelfLocation;
            txtISBN.Text = editingBook.ISBN;
            txtSummary.Text = editingBook.Summary;

            // Yazar ve kategori seçimi
            cmbAuthor.SelectedValue = editingBook.AuthorID;
            if (editingBook.CategoryID.HasValue)
                cmbCategory.SelectedValue = editingBook.CategoryID.Value;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Kitap adý boþ býrakýlamaz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (cmbAuthor.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir yazar seçiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAuthor.Focus();
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Geçerli bir yayýn yýlý giriniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Geçerli bir stok miktarý giriniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStock.Focus();
                return;
            }

            int authorId = (int)cmbAuthor.SelectedValue;
            int? categoryId = cmbCategory.SelectedValue as int?;

            bool success;
            if (isEditMode && editingBook != null)
            {
                success = db.UpdateBook(editingBook.BookID, txtTitle.Text.Trim(), authorId, categoryId, year, stock,
                    txtShelf.Text.Trim(), txtSummary.Text.Trim(), txtISBN.Text.Trim());
            }
            else
            {
                success = db.AddBook(txtTitle.Text.Trim(), authorId, categoryId, year, stock,
                    txtShelf.Text.Trim(), txtSummary.Text.Trim(), txtISBN.Text.Trim());
            }

            if (success)
            {
                MessageBox.Show(isEditMode ? "Kitap baþarýyla güncellendi!" : "Kitap baþarýyla eklendi!",
                    "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ýþlem baþarýsýz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
