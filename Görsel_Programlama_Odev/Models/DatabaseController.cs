using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Görsel_Programlama_Odev.Models
{
    internal class DatabaseController
    {
        private static DatabaseController? instance = null;
        private SqlConnection connection;

        private string server = "localhost\\SQLEXPRESS";
        private string userName = "kutuphane";
        private string password = "kutuphane123";
        private string database = "kutuphane_db";
        private string port = "1433";

        public User? CurrentUser { get; private set; }

        DatabaseController()
        {
            string connectionString = $"Server={server},{port};Database={database};User Id={userName};Password={password};TrustServerCertificate=True;";
            connection = new SqlConnection(connectionString);
        }

        public static DatabaseController Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new DatabaseController();
                }
                return instance;
            }
        }

        public void ConnectToDatabase()
        {
            try
            {
                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                    Console.WriteLine("Veritabanýna baðlantý baþarýlý!");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Veritabanýna baðlanýrken hata oluþtu: " + ex.Message);
            }
        }

        public void DisconnectToDatabase()
        {
            try
            {
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                    Console.WriteLine("Veritabaný baðlantýsý kapatýldý.");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Veritabaný baðlantýsýný kapatýrken hata oluþtu: " + ex.Message);
            }
        }

        public SqlConnection GetConnection()
        {
            if (connection.State == System.Data.ConnectionState.Closed)
            {
                ConnectToDatabase();
            }
            return connection;
        }

        public SqlCommand CreateCommand(string query)
        {
            return new SqlCommand(query, GetConnection());
        }

        public void Dispose()
        {
            DisconnectToDatabase();
            connection?.Dispose();
        }

        public User? AuthenticateUser(string email, string password)
        {
            try
            {
                string query = @"SELECT u.UserID, u.FirstName, u.LastName, u.Email, u.PhoneNumber, u.Password, u.UserTypeId,
                                        s.StudentId
                                 FROM Users u
                                 LEFT JOIN Students s ON u.UserID = s.UserId
                                 WHERE u.Email = @Email AND u.Password = @Password";

                using (SqlCommand cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userType = reader.GetInt32(6);
                            UserRole role = (UserRole)userType;

                            string? studentNumber = null;
                            if (!reader.IsDBNull(7))
                            {
                                studentNumber = reader.GetValue(7)?.ToString();
                            }

                            CurrentUser = new User
                            {
                                UserID = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Surname = reader.GetString(2),
                                Email = reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Password = reader.GetString(5),
                                Role = role,
                                StudentNumber = studentNumber ?? ""
                            };
                            return CurrentUser;
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Giriþ hatasý: " + ex.Message);
                return null;
            }
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public DataTable GetBooks(string? searchText = null, int? categoryId = null, int? authorId = null, int? year = null)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = @"
                    SELECT 
                        b.BookID AS 'ID',
                        b.Title AS 'Kitap Adý',
                        CONCAT(a.FirstName, ' ', a.LastName) AS 'Yazar',
                        b.PublicationYear AS 'Yayýn Yýlý',
                        c.CategoryName AS 'Kategori',
                        b.AvailableStock AS 'Stok',
                        b.ShelfLocation AS 'Raf'
                    FROM Books b
                    INNER JOIN Authors a ON b.AuthorID = a.AuthorID
                    LEFT JOIN Categories c ON b.CategoryID = c.CategoryID
                    WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(searchText))
                    query += " AND (b.Title LIKE @SearchText OR a.FirstName LIKE @SearchText OR a.LastName LIKE @SearchText)";
                if (categoryId.HasValue)
                    query += " AND b.CategoryID = @CategoryID";
                if (authorId.HasValue)
                    query += " AND b.AuthorID = @AuthorID";
                if (year.HasValue)
                    query += " AND b.PublicationYear = @Year";

                query += " ORDER BY b.Title";

                using (var cmd = CreateCommand(query))
                {
                    if (!string.IsNullOrWhiteSpace(searchText))
                        cmd.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");
                    if (categoryId.HasValue)
                        cmd.Parameters.AddWithValue("@CategoryID", categoryId.Value);
                    if (authorId.HasValue)
                        cmd.Parameters.AddWithValue("@AuthorID", authorId.Value);
                    if (year.HasValue)
                        cmd.Parameters.AddWithValue("@Year", year.Value);

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kitap listesi hatasý: " + ex.Message);
            }
            return dt;
        }

        public Book? GetBookById(int bookId)
        {
            try
            {
                string query = @"
                    SELECT b.BookID, b.Title, b.AuthorID, b.CategoryID, b.PublicationYear, 
                           b.TotalStock, b.AvailableStock, b.ShelfLocation, b.Summary, b.ISBN,
                           CONCAT(a.FirstName, ' ', a.LastName) AS AuthorName,
                           c.CategoryName
                    FROM Books b
                    INNER JOIN Authors a ON b.AuthorID = a.AuthorID
                    LEFT JOIN Categories c ON b.CategoryID = c.CategoryID
                    WHERE b.BookID = @BookID";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Book
                            {
                                BookID = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                AuthorID = reader.GetInt32(2),
                                CategoryID = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                                PublicationYear = reader.GetInt32(4),
                                TotalStock = reader.GetInt32(5),
                                AvailableStock = reader.GetInt32(6),
                                ShelfLocation = reader.IsDBNull(7) ? null : reader.GetString(7),
                                Summary = reader.IsDBNull(8) ? null : reader.GetString(8),
                                ISBN = reader.IsDBNull(9) ? null : reader.GetString(9),
                                AuthorName = reader.GetString(10),
                                CategoryName = reader.IsDBNull(11) ? null : reader.GetString(11)
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kitap detay hatasý: " + ex.Message);
            }
            return null;
        }

        public bool CreateBorrowRequest(int userId, int bookId)
        {
            try
            {
                string query = @"INSERT INTO BorrowRequests (UserID, BookID, RequestDate, Status) 
                                 VALUES (@UserID, @BookID, @RequestDate, @Status)";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@BookID", bookId);
                    cmd.Parameters.AddWithValue("@RequestDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Status", (int)BorrowStatus.Pending);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ödünç talebi hatasý: " + ex.Message);
                return false;
            }
        }

        public DataTable GetBorrowRequestsByUser(int userId)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = @"
                    SELECT br.BorrowID, b.Title AS 'Kitap', br.RequestDate AS 'Talep Tarihi',
                           br.DueDate AS 'Son Tarih', br.Status
                    FROM BorrowRequests br
                    INNER JOIN Books b ON br.BookID = b.BookID
                    WHERE br.UserID = @UserID
                    ORDER BY br.RequestDate DESC";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ödünç listesi hatasý: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetAllBorrowRequests(BorrowStatus? statusFilter = null)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = @"
                    SELECT br.BorrowID AS 'ID', 
                           CONCAT(u.FirstName, ' ', u.LastName) AS 'Kullanýcý',
                           b.Title AS 'Kitap', 
                           br.RequestDate AS 'Talep Tarihi',
                           br.DueDate AS 'Son Tarih', 
                           br.Status AS 'Durum'
                    FROM BorrowRequests br
                    INNER JOIN Users u ON br.UserID = u.UserID
                    INNER JOIN Books b ON br.BookID = b.BookID
                    WHERE 1=1";

                if (statusFilter.HasValue)
                    query += " AND br.Status = @Status";

                query += " ORDER BY br.RequestDate DESC";

                using (var cmd = CreateCommand(query))
                {
                    if (statusFilter.HasValue)
                        cmd.Parameters.AddWithValue("@Status", (int)statusFilter.Value);

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Talep listesi hatasý: " + ex.Message);
            }
            return dt;
        }

        public bool UpdateBorrowStatus(int borrowId, BorrowStatus newStatus, DateTime? dueDate = null)
        {
            try
            {
                string query = @"UPDATE BorrowRequests SET Status = @Status";

                if (newStatus == BorrowStatus.Approved)
                    query += ", ApprovalDate = @ApprovalDate";
                if (newStatus == BorrowStatus.Delivered)
                    query += ", DeliveryDate = @DeliveryDate, DueDate = @DueDate";
                if (newStatus == BorrowStatus.Returned)
                    query += ", ReturnDate = @ReturnDate";

                query += " WHERE BorrowID = @BorrowID";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@Status", (int)newStatus);
                    cmd.Parameters.AddWithValue("@BorrowID", borrowId);

                    if (newStatus == BorrowStatus.Approved)
                        cmd.Parameters.AddWithValue("@ApprovalDate", DateTime.Now);
                    if (newStatus == BorrowStatus.Delivered)
                    {
                        cmd.Parameters.AddWithValue("@DeliveryDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@DueDate", dueDate ?? DateTime.Now.AddDays(14));
                    }
                    if (newStatus == BorrowStatus.Returned)
                        cmd.Parameters.AddWithValue("@ReturnDate", DateTime.Now);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Durum güncelleme hatasý: " + ex.Message);
                return false;
            }
        }

        public bool AddBook(string title, int authorId, int? categoryId, int publicationYear, int stock, string? shelfLocation, string? summary, string? isbn)
        {
            try
            {
                string query = @"INSERT INTO Books (Title, AuthorID, CategoryID, PublicationYear, TotalStock, AvailableStock, ShelfLocation, Summary, ISBN) 
                                 VALUES (@Title, @AuthorID, @CategoryID, @PublicationYear, @Stock, @Stock, @ShelfLocation, @Summary, @ISBN)";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@AuthorID", authorId);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryId.HasValue ? categoryId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@PublicationYear", publicationYear);
                    cmd.Parameters.AddWithValue("@Stock", stock);
                    cmd.Parameters.AddWithValue("@ShelfLocation", string.IsNullOrEmpty(shelfLocation) ? DBNull.Value : shelfLocation);
                    cmd.Parameters.AddWithValue("@Summary", string.IsNullOrEmpty(summary) ? DBNull.Value : summary);
                    cmd.Parameters.AddWithValue("@ISBN", string.IsNullOrEmpty(isbn) ? DBNull.Value : isbn);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kitap ekleme hatasý: " + ex.Message);
                return false;
            }
        }

        public bool UpdateBook(int bookId, string title, int authorId, int? categoryId, int publicationYear, int stock, string? shelfLocation, string? summary, string? isbn)
        {
            try
            {
                string query = @"UPDATE Books SET Title=@Title, AuthorID=@AuthorID, CategoryID=@CategoryID, 
                                 PublicationYear=@PublicationYear, TotalStock=@Stock, AvailableStock=@Stock,
                                 ShelfLocation=@ShelfLocation, Summary=@Summary, ISBN=@ISBN
                                 WHERE BookID=@BookID";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookId);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@AuthorID", authorId);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryId.HasValue ? categoryId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@PublicationYear", publicationYear);
                    cmd.Parameters.AddWithValue("@Stock", stock);
                    cmd.Parameters.AddWithValue("@ShelfLocation", string.IsNullOrEmpty(shelfLocation) ? DBNull.Value : shelfLocation);
                    cmd.Parameters.AddWithValue("@Summary", string.IsNullOrEmpty(summary) ? DBNull.Value : summary);
                    cmd.Parameters.AddWithValue("@ISBN", string.IsNullOrEmpty(isbn) ? DBNull.Value : isbn);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kitap güncelleme hatasý: " + ex.Message);
                return false;
            }
        }

        public bool DeleteBook(int bookId)
        {
            try
            {
                string query = "DELETE FROM Books WHERE BookID=@BookID";
                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kitap silme hatasý: " + ex.Message);
                return false;
            }
        }

        public DataTable GetAllUsers(UserRole? roleFilter = null)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = @"SELECT u.UserID AS 'ID', u.FirstName AS 'Ad', u.LastName AS 'Soyad', 
                                 u.Email AS 'E-posta', s.StudentId AS 'Öðrenci No', 
                                 u.PhoneNumber AS 'Telefon', u.UserTypeId AS 'Rol'
                                 FROM Users u
                                 LEFT JOIN Students s ON u.UserID = s.UserId
                                 WHERE 1=1";

                if (roleFilter.HasValue)
                    query += " AND u.UserTypeId = @Role";

                query += " ORDER BY u.FirstName, u.LastName";

                using (var cmd = CreateCommand(query))
                {
                    if (roleFilter.HasValue)
                        cmd.Parameters.AddWithValue("@Role", (int)roleFilter.Value);

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kullanýcý listesi hatasý: " + ex.Message);
            }
            return dt;
        }

        public bool AddStaff(string name, string surname, string email, string phone, string password, UserRole role)
        {
            try
            {
                string query = @"INSERT INTO Users (FirstName, LastName, Email, PhoneNumber, Password, UserTypeId) 
                                 VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @Password, @UserTypeId)";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@FirstName", name);
                    cmd.Parameters.AddWithValue("@LastName", surname);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phone);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@UserTypeId", (int)role);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Personel ekleme hatasý: " + ex.Message);
                return false;
            }
        }

        public bool UpdateUserRole(int userId, UserRole newRole)
        {
            try
            {
                string query = "UPDATE Users SET UserTypeId=@UserTypeId WHERE UserID=@UserID";
                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@UserTypeId", (int)newRole);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Rol güncelleme hatasý: " + ex.Message);
                return false;
            }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                string deleteStudentQuery = "DELETE FROM Students WHERE UserId=@UserID";
                using (var cmd = CreateCommand(deleteStudentQuery))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }

                string query = "DELETE FROM Users WHERE UserID=@UserID";
                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kullanýcý silme hatasý: " + ex.Message);
                return false;
            }
        }

        public DataTable GetDailySummary(DateTime date)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = @"
            SELECT 
                (SELECT COUNT(*) FROM BorrowRequests 
                 WHERE CONVERT(DATE, DeliveryDate) = CONVERT(DATE, @Date)) AS 'Verilen Kitap',      
                (SELECT COUNT(*) FROM BorrowRequests 
                 WHERE CONVERT(DATE, ReturnDate) = CONVERT(DATE, @Date)) AS 'Ýade Edilen',
                (SELECT COUNT(*) FROM BorrowRequests 
                 WHERE DueDate IS NOT NULL AND CONVERT(DATE, DueDate) < CONVERT(DATE, GETDATE()) AND Status = 2) AS 'Geciken'";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@Date", date.Date);
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Günlük özet hatasý: " + ex.Message);
                MessageBox.Show($"Günlük özet hatasý: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public DataTable GetOverdueBooks()
        {
            DataTable dt = new DataTable();
            try
            {
                string query = @"
                    SELECT br.BorrowID AS 'ID',
                           CONCAT(u.FirstName, ' ', u.LastName) AS 'Kullanýcý',
                           b.Title AS 'Kitap',
                           br.DueDate AS 'Son Tarih',
                           DATEDIFF(day, br.DueDate, GETDATE()) AS 'Gecikme (Gün)'
                    FROM BorrowRequests br
                    INNER JOIN Users u ON br.UserID = u.UserID
                    INNER JOIN Books b ON br.BookID = b.BookID
                    WHERE br.DueDate < GETDATE() AND br.Status = 2
                    ORDER BY br.DueDate";

                using (var cmd = CreateCommand(query))
                {
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Geciken kitap listesi hatasý: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetMostBorrowedBooks(int topN = 10)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = $@"
                    SELECT TOP {topN} b.Title AS 'Kitap', 
                           CONCAT(a.FirstName, ' ', a.LastName) AS 'Yazar',
                           COUNT(br.BorrowID) AS 'Ödünç Sayýsý'
                    FROM Books b
                    INNER JOIN Authors a ON b.AuthorID = a.AuthorID
                    LEFT JOIN BorrowRequests br ON b.BookID = br.BookID
                    GROUP BY b.BookID, b.Title, a.FirstName, a.LastName
                    ORDER BY COUNT(br.BorrowID) DESC";

                using (var cmd = CreateCommand(query))
                {
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("En çok ödünç kitap hatasý: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetBorrowStatistics(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = @"
                    SELECT 
                        CAST(RequestDate AS DATE) AS 'Tarih',
                        COUNT(*) AS 'Talep Sayýsý',
                        SUM(CASE WHEN Status >= 2 THEN 1 ELSE 0 END) AS 'Teslim Edilen',
                        SUM(CASE WHEN Status = 3 THEN 1 ELSE 0 END) AS 'Ýade Edilen'
                    FROM BorrowRequests
                    WHERE RequestDate BETWEEN @StartDate AND @EndDate
                    GROUP BY CAST(RequestDate AS DATE)
                    ORDER BY CAST(RequestDate AS DATE)";

                using (var cmd = CreateCommand(query))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ýstatistik hatasý: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetCategories()
        {
            DataTable dt = new DataTable();
            try
            {
                string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
                using (var cmd = CreateCommand(query))
                {
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kategori listesi hatasý: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetAuthors()
        {
            DataTable dt = new DataTable();
            try
            {
                string query = "SELECT AuthorID, CONCAT(FirstName, ' ', LastName) AS AuthorName FROM Authors ORDER BY FirstName, LastName";
                using (var cmd = CreateCommand(query))
                {
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Yazar listesi hatasý: " + ex.Message);
            }
            return dt;
        }
    }
}
