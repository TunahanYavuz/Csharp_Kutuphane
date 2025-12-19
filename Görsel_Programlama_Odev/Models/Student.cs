using System;
using System.Data;

namespace Görsel_Programlama_Odev.Models
{
    /// <summary>
    /// Student (Öðrenci) kullanýcý iþlemlerini yöneten sýnýf
    /// </summary>
    internal class Student
    {
        private readonly DatabaseController db;
        private readonly int userId;

        public Student(int userId)
        {
            db = DatabaseController.Instance;
            this.userId = userId;
        }

        /// <summary>
        /// Kitaplarý filtreler (Kategori, yazar, yayýn yýlý)
        /// </summary>
        public DataTable FilterBooks(string? searchText = null, int? categoryId = null, int? authorId = null, int? year = null)
        {
            return db.GetBooks(searchText, categoryId, authorId, year);
        }

        /// <summary>
        /// Hýzlý arama yapar
        /// </summary>
        public DataTable FastSearch(string searchText)
        {
            return db.GetBooks(searchText, null, null, null);
        }

        /// <summary>
        /// Kitap detaylarýný görüntüler (özet, stok, raf bilgisi)
        /// </summary>
        public Book? ViewBookDetails(int bookId)
        {
            return db.GetBookById(bookId);
        }

        /// <summary>
        /// Kitap ödünç alma talebi oluþturur
        /// </summary>
        public bool BorrowBook(int bookId)
        {
            return db.CreateBorrowRequest(userId, bookId);
        }

        /// <summary>
        /// Ödünç alýnan kitaplarý gösterir
        /// Durum: Beklemede, Onaylandý, Teslim edildi, Gecikmiþ
        /// </summary>
        public DataTable ShowBorrowedBooks()
        {
            return db.GetBorrowRequestsByUser(userId);
        }

        /// <summary>
        /// Ödünç alma geçmiþini gösterir
        /// </summary>
        public DataTable GetBorrowHistory()
        {
            return db.GetBorrowRequestsByUser(userId);
        }

        /// <summary>
        /// Kategorileri listeler
        /// </summary>
        public DataTable GetCategories()
        {
            return db.GetCategories();
        }

        /// <summary>
        /// Yazarlarý listeler
        /// </summary>
        public DataTable GetAuthors()
        {
            return db.GetAuthors();
        }

        /// <summary>
        /// Aktif ödünç kitaplarý (Teslim edilmiþ durumda olanlar)
        /// </summary>
        public DataTable GetActiveLoans()
        {
            var allBorrows = db.GetBorrowRequestsByUser(userId);
            var activeBorrows = allBorrows.Clone(); // Ayný yapýda boþ tablo

            foreach (DataRow row in allBorrows.Rows)
            {
                if (row["Status"] != DBNull.Value)
                {
                    var status = (BorrowStatus)Convert.ToInt32(row["Status"]);
                    if (status == BorrowStatus.Delivered)
                    {
                        activeBorrows.ImportRow(row);
                    }
                }
            }

            return activeBorrows;
        }

        /// <summary>
        /// Gecikmiþ kitaplarý listeler
        /// </summary>
        public DataTable GetOverdueBooks()
        {
            var allBorrows = db.GetBorrowRequestsByUser(userId);
            var overdueBorrows = allBorrows.Clone();

            foreach (DataRow row in allBorrows.Rows)
            {
                if (row["Status"] != DBNull.Value && row["DueDate"] != DBNull.Value)
                {
                    var status = (BorrowStatus)Convert.ToInt32(row["Status"]);
                    var dueDate = Convert.ToDateTime(row["DueDate"]);
                    
                    if (status == BorrowStatus.Delivered && dueDate < DateTime.Now)
                    {
                        overdueBorrows.ImportRow(row);
                    }
                }
            }

            return overdueBorrows;
        }
    }
}
