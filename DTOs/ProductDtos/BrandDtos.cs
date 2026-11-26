namespace Afrodite.DTOs
{
    public class BrandDto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tự động tạo CategoryId
        public int BrandId { get; set; }

        public string Name { get; set; }
         // Mối quan hệ với Products
        public virtual ICollection<Products> Products { get; set; } = new List<Products>(); // Một danh mục có nhiều sản phẩm
    }
}