// Afrodite/Models/TransactionHistories.cs
// Lịch sử giao dịch Models
// Afrodite/Models/TransactionHistories.cs

namespace Afrodite.Models
{
    public class TransactionHistories
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tạo TransactionId
        public int TransactionId { get; set; }

        [Required]
        public string UserId { get; set; } // Khóa ngoại đến Users

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Định dạng số thập phân
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now; // Ngày giao dịch

        [ForeignKey("UserId")] // Thiết lập khóa ngoại
        public virtual Users User { get; set; } // Điều hướng đến Users
    }
}