// Afrodite/Models/Orders.cs
// Đặt hàng Models

namespace Afrodite.Models
{
    public class Orders
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tạo OrderId
        public int OrderId { get; set; }

        [Required]
        public string UserId { get; set; } // Khóa ngoại đến Users

        public DateTime OrderDate { get; set; } = DateTime.Now; // Ngày đặt hàng

        [Column(TypeName = "decimal(18,2)")] // Định dạng số thập phân
        public decimal TotalAmount { get; set; } // Tổng giá trị đơn hàng

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Chờ xác nhận"; // Trạng thái mặc định là "Chờ xác nhận"

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; } // Số điện thoại khách hàng

        [Required]
        [StringLength(255)]
        public string DeliveryAddress { get; set; } // Địa chỉ giao hàng

        [ForeignKey("UserId")] // Thiết lập khóa ngoại
        public virtual Users User { get; set; } // Điều hướng đến Users

        // Mối quan hệ với OrderItems
        public virtual ICollection<OrderItems> OrderItems { get; set; } = new List<OrderItems>(); // Một đơn hàng có nhiều mục

        public void CalculateTotalAmount(decimal couponDiscount)
        {
            TotalAmount = Math.Max(0, OrderItems.Sum(item => item.Price * item.Quantity) - couponDiscount);
        }
    }
}