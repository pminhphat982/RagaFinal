using Microsoft.AspNetCore.Mvc; // Sử dụng các lớp và phương thức từ ASP.NET Core MVC
using Afrodite.Models; // Sử dụng các lớp mô hình từ namespace Afrodite.Models
using Afrodite.DTOs.AdminDtos; // Sử dụng các lớp DTO từ namespace Afrodite.DTOs.AdminDtos
using System.Linq; // Sử dụng các phương thức LINQ để truy vấn dữ liệu
using System.Collections.Generic; // Sử dụng các lớp và phương thức từ namespace System.Collections.Generic
using System.Security.Claims;

namespace Afrodite.Controllers
{
    public class ManageOrderController : Controller
    {
        private readonly ApplicationDbContext _context; // Khai báo một biến private _context để lưu trữ đối tượng ApplicationDbContext

        // Constructor nhận một đối tượng ApplicationDbContext và gán nó cho biến _context
        public ManageOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Action Order trả về danh sách các đơn hàng
        public IActionResult Order()
        {
            // Lấy danh sách tất cả các đơn hàng từ cơ sở dữ liệu và chuyển đổi chúng thành OrderDto
            var orders = _context.Orders
                .Select(o => new OrderDto
                {
                    OrderId = o.OrderId,
                    UserId = o.UserId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status ?? "Chờ xác nhận", // Đảm bảo trạng thái mặc định là "Chờ xác nhận"
                    OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        OrderItemId = oi.OrderItemId,
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        Price = oi.Price
                    }).ToList()
                }).ToList();

            // Truyền danh sách trạng thái vào ViewData
            ViewData["OrderStatuses"] = new List<string> { "Chờ xác nhận", "Đang giao", "Đã giao", "Đã hủy" };

            // Trả về view Order.cshtml với danh sách OrderDto
            return View(orders);
        }

        // Action Details trả về chi tiết của một đơn hàng cụ thể
        public IActionResult Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId từ Identity
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Home");
            }

            var order = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Select(o => new OrderDto
                {
                    OrderId = o.OrderId,
                    UserId = o.UserId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    PhoneNumber = o.PhoneNumber, // Ensure PhoneNumber is included
                    DeliveryAddress = o.DeliveryAddress, // Ensure DeliveryAddress is included
                    OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        Price = oi.Price,
                        ProductName = oi.Product.Name,
                        ProductImageUrl = oi.Product.ImageUrl
                    }).ToList()
                })
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("UserOrders");
            }

            decimal couponDiscount = 0; // Thay bằng giá trị giảm giá thực tế nếu có
            order.CalculateTotalAmount(couponDiscount);

            var orderDto = new OrderDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                OrderItems = order.OrderItems.Select(item => new OrderItemDto
                {
                    ProductName = item.ProductName, // Use ProductName instead of Product.Name
                    ProductImageUrl = item.ProductImageUrl, // Use ProductImageUrl instead of Product.ImageUrl
                    Quantity = item.Quantity,
                    Price = item.Price
                }).ToList()
            };

            return View(order); // Pass the complete OrderDto object to the view
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == id);
            if (order == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("Order");
            }

            // Cập nhật trạng thái của đơn hàng
            order.Status = status; // Save the updated status, including "Đã giao"
            _context.SaveChanges();

            // Ensure the updated status is reflected in the response
            TempData["Success"] = $"Trạng thái đơn hàng đã được cập nhật thành '{status}'.";
            return RedirectToAction("Order");
        }

        [HttpPost]
        public IActionResult DeleteOrder(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return RedirectToAction("Order");
        }

        // Hiển thị danh sách đơn hàng của người dùng hiện tại
        public IActionResult UserOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId từ Identity
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Home");
            }

            var orders = _context.Orders
                .Where(o => o.UserId == userId)
                .Select(o => new OrderDto
                {
                    OrderId = o.OrderId,
                    UserId = o.UserId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        OrderItemId = oi.OrderItemId,
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        Price = oi.Price
                    }).ToList()
                }).ToList();

            return View(orders);
        }

        // Hủy đơn hàng
        [HttpPost]
        public IActionResult CancelOrder(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId từ Identity
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Bạn cần đăng nhập để hủy đơn hàng.";
                return RedirectToAction("UserOrders");
            }

            var order = _context.Orders.FirstOrDefault(o => o.OrderId == id && o.UserId == userId);
            if (order == null || order.Status == "Completed")
            {
                TempData["Error"] = "Không thể hủy đơn hàng này.";
                return RedirectToAction("UserOrders");
            }

            // Cập nhật trạng thái đơn hàng thành "Đã hủy"
            order.Status = "Đã hủy";
            _context.SaveChanges();

            TempData["Success"] = "Đơn hàng đã được hủy.";
            return RedirectToAction("UserOrders");
        }

    }
}