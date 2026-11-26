namespace Afrodite.Models
{
public class Brand
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int BrandId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    // Mối quan hệ với Products
    public virtual ICollection<Products> Products { get; set; } = new List<Products>();
}
}