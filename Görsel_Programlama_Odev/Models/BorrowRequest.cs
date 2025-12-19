namespace Görsel_Programlama_Odev.Models
{
    public enum BorrowStatus
    {
        Pending = 0,        // Beklemede
        Approved = 1,       // Onaylandý
        Delivered = 2,      // Teslim Edildi
        Returned = 3,       // Ýade Edildi
        Overdue = 4         // Gecikmiþ
    }

    public class BorrowRequest
    {
        public int BorrowID { get; set; }
        public int UserID { get; set; }
        public int BookID { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime? DueDate { get; set; }
        public BorrowStatus Status { get; set; } = BorrowStatus.Pending;

        // Navigation properties for display
        public string? UserName { get; set; }
        public string? BookTitle { get; set; }

        public string StatusText => Status switch
        {
            BorrowStatus.Pending => "Beklemede",
            BorrowStatus.Approved => "Onaylandý",
            BorrowStatus.Delivered => "Teslim Edildi",
            BorrowStatus.Returned => "Ýade Edildi",
            BorrowStatus.Overdue => "Gecikmiþ",
            _ => "Bilinmiyor"
        };
    }
}
