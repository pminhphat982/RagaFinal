// Afrodite/Models/Users.cs
// Người dùng Models
// Afrodite/Models/Users.cs

namespace Afrodite.Models
{
    public class Users : IdentityUser // Kế thừa từ IdentityUser
    {
        // Không cần định nghĩa lại UserId và PasswordHash

        public string? FullName { get; set; }

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now; // Ngày tạo tài khoản

        //Phần này thêm cho Admin
        public DateTime HireDate { get; set; } = DateTime.Now; // Ngày tuyển dụng
        //____________________________________________

        // Mối quan hệ với Orders
        public virtual ICollection<Orders> Orders { get; set; } = new List<Orders>(); // Một người dùng có nhiều đơn hàng

        // Mối quan hệ với TransactionHistories
        public virtual ICollection<TransactionHistories> TransactionHistories { get; set; } = new List<TransactionHistories>(); // Một người dùng có nhiều giao dịch

        // Mối quan hệ với Cart
        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>(); // Một người dùng có nhiều giỏ hàng
    }
}