using Görsel_Programlama_Odev.Models;
using Microsoft.Data.SqlClient;

namespace Görsel_Programlama_Odev
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.ResizeBegin += Form1_ResizeBegin;
            this.ResizeEnd += Form1_ResizeEnd;
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel2.BackColor = Color.Transparent;
            tableLayoutPanel3.BackColor = Color.Transparent;
        }

        public void Form1_ResizeBegin(object? sender, EventArgs e)
        {
            this.SuspendLayout();
        }
        
        public void Form1_ResizeEnd(object? sender, EventArgs e)
        {
            this.ResumeLayout(true);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
            tableLayoutPanel1.Dock = DockStyle.Fill;
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
            tableLayoutPanel2.Dock = DockStyle.Fill;
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {
            tableLayoutPanel3.Dock = DockStyle.Fill;
        }

        private bool addUser(string name, string surname, string email, string studentNumber, string phone, string password)
        {
            SqlTransaction? transaction = null;
            try
            {
                var db = DatabaseController.Instance;
                db.ConnectToDatabase();
                var connection = db.GetConnection();
                
                // Transaction baþlat (her iki iþlem de baþarýlý olmalý)
                transaction = connection.BeginTransaction();
                
                // 1. Kullanýcýyý Users tablosuna ekle ve ID'sini al
                var userCommand = new SqlCommand(
                    "INSERT INTO Users (FirstName, LastName, Email, PhoneNumber, Password, UserTypeId) " +
                    "OUTPUT INSERTED.UserID " +
                    "VALUES (@Name, @Surname, @Email, @Phone, @Password, 0)", 
                    connection, transaction);
                
                userCommand.Parameters.AddWithValue("@Name", name);
                userCommand.Parameters.AddWithValue("@Surname", surname);
                userCommand.Parameters.AddWithValue("@Email", email);
                userCommand.Parameters.AddWithValue("@Phone", phone);
                userCommand.Parameters.AddWithValue("@Password", password);
                
                // Yeni eklenen kullanýcýnýn ID'sini al
                int newUserId = (int)userCommand.ExecuteScalar();
                
                // 2. Öðrenciyi Students tablosuna ekle
                var studentCommand = new SqlCommand(
                    "INSERT INTO Students (StudentId, UserId, EnrollmentDate) " +
                    "VALUES (@StudentId, @UserId, @EnrollmentDate)", 
                    connection, transaction);
                
                studentCommand.Parameters.AddWithValue("@StudentId", studentNumber);
                studentCommand.Parameters.AddWithValue("@UserId", newUserId);
                studentCommand.Parameters.AddWithValue("@EnrollmentDate", DateTime.Now);
                
                studentCommand.ExecuteNonQuery();
                
                // Her iki iþlem de baþarýlý ise commit et
                transaction.Commit();
                
                return true;
            }
            catch (Exception ex)
            {
                // Hata durumunda rollback yap
                transaction?.Rollback();
                MessageBox.Show("Kayýt hatasý: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            // Validasyon kontrolleri
            if (string.IsNullOrWhiteSpace(name.Text) || 
                string.IsNullOrWhiteSpace(surname.Text) ||
                string.IsNullOrWhiteSpace(email.Text) ||
                string.IsNullOrWhiteSpace(studentNumber.Text) ||
                string.IsNullOrWhiteSpace(phone.Text) ||
                string.IsNullOrWhiteSpace(password.Text))
            {
                MessageBox.Show("Lütfen tüm alanlarý doldurunuz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (addUser(name.Text.Trim(), surname.Text.Trim(),
                email.Text.Trim(), studentNumber.Text.Trim(),
                phone.Text.Trim(), password.Text.Trim()))
            {
                MessageBox.Show("Kayýt Baþarýlý! Lütfen Giriþ Yapýnýz", "Baþarý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Kayýt Baþarýsýz! Tekrar Deneyiniz", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
