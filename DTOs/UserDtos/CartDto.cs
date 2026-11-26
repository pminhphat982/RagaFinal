namespace Afrodite.DTOs
{
    public class CartDto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tạo CartId
        public int CartId { get; set; }

        [Required]
        public string UserId { get; set; } // Khóa ngoại đến Users

        public DateTime CreatedAt { get; set; } = DateTime.Now; // Ngày tạo giỏ hàng

        [ForeignKey("UserId")] // Thiết lập khóa ngoại
        public virtual Users User { get; set; } // Điều hướng đến Users
    }
}