// Afrodite/Data/ApplicationDbContext.
namespace Afrodite.Data
{
    public class ApplicationDbContext : IdentityDbContext<Users , IdentityRole, string> // Kế thừa từ IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TransactionHistories> TransactionHistories { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Brand> Brand { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình mối quan hệ giữa Users và Orders
            modelBuilder.Entity<Orders>()
                .HasOne(o => o.User) // Mỗi đơn hàng có một người dùng
                .WithMany(u => u.Orders) // Một người dùng có nhiều đơn hàng
                .HasForeignKey(o => o.UserId); // Khóa ngoại

            // Cấu hình mối quan hệ giữa Orders và OrderItems
            modelBuilder.Entity<OrderItems>()
                .HasOne(oi => oi.Order) // Mỗi mục đơn hàng thuộc về một đơn hàng
                .WithMany(o => o.OrderItems) // Một đơn hàng có nhiều mục
                .HasForeignKey(oi => oi.OrderId); // Khóa ngoại

            // Cấu hình mối quan hệ giữa OrderItems và Products
            modelBuilder.Entity<OrderItems>()
                .HasOne(oi => oi.Product) // Mỗi mục đơn hàng thuộc về một sản phẩm
                .WithMany(p => p.OrderItems) // Một sản phẩm có thể có nhiều mục đơn hàng
                .HasForeignKey(oi => oi.ProductId); // Khóa ngoại

            // Cấu hình mối quan hệ giữa Categories và Products
            modelBuilder.Entity<Products>()
                .HasOne(p => p.Category) // Mỗi sản phẩm thuộc về một danh mục
                .WithMany(c => c.Products) // Một danh mục có nhiều sản phẩm
                .HasForeignKey(p => p.CategoryId); // Khóa ngoại

            // Cấu hình mối quan hệ giữa Users và TransactionHistories
            modelBuilder.Entity<TransactionHistories>()
                .HasOne(th => th.User) // Mỗi giao dịch thuộc về một người dùng
                .WithMany(u => u.TransactionHistories) // Một người dùng có nhiều giao dịch
                .HasForeignKey(th => th.UserId); // Khóa ngoại

            // Cấu hình mối quan hệ giữa Users và Carts
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User) // Mỗi giỏ hàng thuộc về một người dùng
                .WithMany(u => u.Carts) // Một người dùng có nhiều giỏ hàng
                .HasForeignKey(c => c.UserId); // Khóa ngoại


            modelBuilder.Entity<IdentityUserRole<string>>()
                   .HasOne<IdentityRole>()
                   .WithMany()
                   .HasForeignKey(ur => ur.RoleId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}