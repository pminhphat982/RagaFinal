// Afrodite/Models/Categories.cs
// Danh mục Models

namespace Afrodite.Models
{
    public class Categories
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tạo CategoryId
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        // Mối quan hệ với Products
        public virtual ICollection<Products> Products { get; set; } = new List<Products>(); // Một danh mục có nhiều sản phẩm
    }
}