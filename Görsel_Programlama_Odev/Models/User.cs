namespace Görsel_Programlama_Odev.Models
{
    public enum UserRole
    {
        Student = 0,    // Öðrenci
        Staff = 1,      // Kütüphane Personeli
        Admin = 2       // Yönetici
    }

    public class User
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Student;

        public string FullName => $"{Name} {Surname}";
    }
}
