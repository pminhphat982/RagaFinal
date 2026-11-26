using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Afrodite.DTOs.AdminDtos
{
    public class OrderDto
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
        public string Status { get; set; } // Trạng thái đơn hàng

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; } // Số điện thoại khách hàng

        [Required]
        [StringLength(255)]
        public string DeliveryAddress { get; set; } // Địa chỉ giao hàng

        // Mối quan hệ với OrderItems
        public virtual ICollection<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>(); // Một đơn hàng có nhiều mục

        public void CalculateTotalAmount(decimal couponDiscount)
        {
            TotalAmount = Math.Max(0, OrderItems.Sum(item => item.Price * item.Quantity) - couponDiscount);
        }
    }

    public class OrderItemDto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tạo OrderItemId
        public int OrderItemId { get; set; }

        [Required]
        public int ProductId { get; set; } // Khóa ngoại đến Products

        [Required]
        public int Quantity { get; set; } // Số lượng sản phẩm

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Định dạng số thập phân
        public decimal Price { get; set; } // Giá sản phẩm tại thời điểm đặt hàng

        // Thêm thông tin sản phẩm
        public string ProductName { get; set; } // Tên sản phẩm
        public string ProductImageUrl { get; set; } // URL hình ảnh sản phẩm
    }
}