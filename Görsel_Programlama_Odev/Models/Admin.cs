using System;
using System.Data;

namespace Görsel_Programlama_Odev.Models
{
    /// <summary>
    /// Admin kullanýcý iþlemlerini yöneten sýnýf
    /// </summary>
    internal class Admin
    {
        private readonly DatabaseController db;

        public Admin()
        {
            db = DatabaseController.Instance;
        }

        /// <summary>
        /// Yeni kitap ekler
        /// </summary>
        public bool AddBook(string title, int authorId, int? categoryId, int publicationYear, int stock, string? shelfLocation, string? summary, string? isbn)
        {
            return db.AddBook(title, authorId, categoryId, publicationYear, stock, shelfLocation, summary, isbn);
        }

        /// <summary>
        /// Kitap bilgilerini günceller
        /// </summary>
        public bool UpdateBookInfo(int bookId, string title, int authorId, int? categoryId, int publicationYear, int stock, string? shelfLocation, string? summary, string? isbn)
        {
            return db.UpdateBook(bookId, title, authorId, categoryId, publicationYear, stock, shelfLocation, summary, isbn);
        }

        /// <summary>
        /// Kitap siler
        /// </summary>
        public bool RemoveBook(int bookId)
        {
            return db.DeleteBook(bookId);
        }

        /// <summary>
        /// Kitap stok yönetimi - stok bilgilerini getirir
        /// </summary>
        public DataTable GetStockManagement()
        {
            return db.GetBooks();
        }

        /// <summary>
        /// Yeni personel ekler
        /// </summary>
        public bool AddUser(string name, string surname, string email, string phone, string password, UserRole role)
        {
            return db.AddStaff(name, surname, email, phone, password, role);
        }

        /// <summary>
        /// Kullanýcý siler
        /// </summary>
        public bool RemoveUser(int userId)
        {
            return db.DeleteUser(userId);
        }

        /// <summary>
        /// Kullanýcý rolünü günceller
        /// </summary>
        public bool UpdateUser(int userId, UserRole newRole)
        {
            return db.UpdateUserRole(userId, newRole);
        }

        /// <summary>
        /// Tüm öðrencileri listeler
        /// </summary>
        public DataTable ShowStudents()
        {
            return db.GetAllUsers(UserRole.Student);
        }

        /// <summary>
        /// Tüm kullanýcýlarý listeler
        /// </summary>
        public DataTable ShowAllUsers(UserRole? roleFilter = null)
        {
            return db.GetAllUsers(roleFilter);
        }

        /// <summary>
        /// Günlük, haftalýk, aylýk istatistik raporu oluþturur
        /// </summary>
        public DataTable GenerateReports(DateTime startDate, DateTime endDate)
        {
            return db.GetBorrowStatistics(startDate, endDate);
        }

        /// <summary>
        /// Günlük özet raporu
        /// </summary>
        public DataTable GetDailySummary(DateTime date)
        {
            return db.GetDailySummary(date);
        }

        /// <summary>
        /// En çok ödünç alýnan kitaplarý gösterir
        /// </summary>
        public DataTable ShowMostBorrowedBooks(int topN = 10)
        {
            return db.GetMostBorrowedBooks(topN);
        }

        /// <summary>
        /// Geciken kitaplarý listeler
        /// </summary>
        public DataTable GetOverdueBooks()
        {
            return db.GetOverdueBooks();
        }

        /// <summary>
        /// Tüm ödünç taleplerini getirir
        /// </summary>
        public DataTable GetAllBorrowRequests(BorrowStatus? statusFilter = null)
        {
            return db.GetAllBorrowRequests(statusFilter);
        }
    }
}
