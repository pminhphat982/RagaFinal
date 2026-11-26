using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Afrodite.Models
{
    public class Products
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tạo ProductId
        public int ProductId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Định dạng số thập phân
        public decimal Price { get; set; }
        [Required]
        public string ImageUrl { get; set; }
        [Required]
        [StringLength(200)]
        public string ShortDescription { get; set; }
        [Required]
        public string Description { get; set; }

        public int Stock { get; set; } // Số lượng trong kho

        [Required]
        public int CategoryId { get; set; } // Khóa ngoại đến Categories

        [ForeignKey("CategoryId")] // Thiết lập khóa ngoại
        public virtual Categories Category { get; set; } // Điều hướng đến Categories

        [Required]
        public int BrandId { get; set; } // Khóa ngoại đến Brands

        [ForeignKey("BrandId")] // Thiết lập khóa ngoại
        public virtual Brand Brand { get; set; } // Điều hướng đến Brands

        public virtual ICollection<OrderItems> OrderItems { get; set; } = new List<OrderItems>(); // Một sản phẩm có nhiều mục đơn hàng
    }
}