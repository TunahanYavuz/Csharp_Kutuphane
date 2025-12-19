using Görsel_Programlama_Odev.Models;

namespace Görsel_Programlama_Odev.Forms
{
    public partial class BookDetailForm : Form
    {
        private readonly Book book;

        public BookDetailForm(Book book)
        {
            InitializeComponent();
            this.book = book;
            LoadBookDetails();
        }

        private void LoadBookDetails()
        {
            lblTitle.Text = book.Title;
            lblAuthor.Text = $"Yazar: {book.AuthorName}";
            lblCategory.Text = $"Kategori: {book.CategoryName ?? "Belirtilmemiþ"}";
            lblYear.Text = $"Yayýn Yýlý: {book.PublicationYear}";
            lblStock.Text = $"Mevcut Stok: {book.AvailableStock} / {book.TotalStock}";
            lblShelf.Text = $"Raf Konumu: {book.ShelfLocation ?? "Belirtilmemiþ"}";
            lblISBN.Text = $"ISBN: {book.ISBN ?? "Belirtilmemiþ"}";
            txtSummary.Text = book.Summary ?? "Özet bulunmamaktadýr.";

            // Stok durumuna göre renk
            if (book.AvailableStock > 0)
            {
                lblStock.ForeColor = Color.Green;
            }
            else
            {
                lblStock.ForeColor = Color.Red;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
