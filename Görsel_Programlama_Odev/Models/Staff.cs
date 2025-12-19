using System;
using System.Data;

namespace Görsel_Programlama_Odev.Models
{
    /// <summary>
    /// Staff (Personel) kullanýcý iþlemlerini yöneten sýnýf
    /// </summary>
    internal class Staff
    {
        private readonly DatabaseController db;

        public Staff()
        {
            db = DatabaseController.Instance;
        }

        /// <summary>
        /// Tüm ödünç taleplerini gösterir
        /// </summary>
        public DataTable ShowBorrowRequests(BorrowStatus? statusFilter = null)
        {
            return db.GetAllBorrowRequests(statusFilter);
        }

        /// <summary>
        /// Ödünç talebinin durumunu günceller
        /// Beklemede -> Onaylandý -> Teslim edildi -> Ýade edildi
        /// </summary>
        public bool UpdateBorrowStatus(int borrowId, BorrowStatus newStatus, DateTime? dueDate = null)
        {
            return db.UpdateBorrowStatus(borrowId, newStatus, dueDate);
        }

        /// <summary>
        /// Talep onaylar
        /// </summary>
        public bool ApproveBorrowRequest(int borrowId)
        {
            return db.UpdateBorrowStatus(borrowId, BorrowStatus.Approved);
        }

        /// <summary>
        /// Kitabý teslim eder
        /// </summary>
        public bool DeliverBook(int borrowId, DateTime? dueDate = null)
        {
            return db.UpdateBorrowStatus(borrowId, BorrowStatus.Delivered, dueDate);
        }

        /// <summary>
        /// Kitabý iade alýr
        /// </summary>
        public bool ReturnBook(int borrowId)
        {
            return db.UpdateBorrowStatus(borrowId, BorrowStatus.Returned);
        }

        /// <summary>
        /// Günlük geçmiþi gösterir
        /// Verilen, iade edilen, geciken kitaplar
        /// </summary>
        public DataTable ShowDailyHistory(DateTime date)
        {
            return db.GetDailySummary(date);
        }

        /// <summary>
        /// Geciken kitaplarý listeler
        /// </summary>
        public DataTable GetOverdueBooks()
        {
            return db.GetOverdueBooks();
        }

        /// <summary>
        /// Belirli bir kitabýn detaylarýný getirir
        /// </summary>
        public Book? GetBookDetails(int bookId)
        {
            return db.GetBookById(bookId);
        }

        /// <summary>
        /// Kitap arama
        /// </summary>
        public DataTable SearchBooks(string? searchText = null, int? categoryId = null, int? authorId = null, int? year = null)
        {
            return db.GetBooks(searchText, categoryId, authorId, year);
        }
    }
}
