// Afrodite/Models/OrderItems.cs
// Sản phẩm được đặt hàng trong Orders

namespace Afrodite.Models
{
    public class OrderItems
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tạo OrderItemId
        public int OrderItemId { get; set; }

        [Required]
        public int OrderId { get; set; } // Khóa ngoại đến Orders

        [Required]
        public int ProductId { get; set; } // Khóa ngoại đến Products

        [Required]
        public int Quantity { get; set; } // Số lượng sản phẩm

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Định dạng số thập phân
        public decimal Price { get; set; } // Giá sản phẩm tại thời điểm đặt hàng

        [ForeignKey("OrderId")] // Thiết lập khóa ngoại
        public virtual Orders Order { get; set; } // Điều hướng đến Orders

        [ForeignKey("ProductId")] // Thiết lập khóa ngoại
        public virtual Products Product { get; set; } // Điều hướng đến Products
    }
}