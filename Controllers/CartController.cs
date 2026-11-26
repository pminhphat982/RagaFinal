using Microsoft.AspNetCore.Mvc;
using Afrodite.Models;
using Afrodite.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System.Security.Claims;
using Stripe;

namespace Afrodite.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart") ?? new List<OrderItems>();
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart") ?? new List<OrderItems>();

            var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
            if (cartItem == null)
            {
                cart.Add(new OrderItems
                {
                    ProductId = product.ProductId,
                    Quantity = 1,
                    Price = product.Price,
                    Product = product // Bao gồm thông tin sản phẩm đầy đủ
                });
            }
            else
            {
                cartItem.Quantity++;
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart") ?? new List<OrderItems>();

            var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
            if (cartItem != null)
            {
                cartItem.Quantity = quantity;
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            var total = cart.Sum(c => c.Price * c.Quantity).ToString("N0");
            return Json(new { success = true, total = total, itemTotal = (cartItem.Price * cartItem.Quantity).ToString("N0") });
        }

        [HttpPost]
        public IActionResult Checkout(string deliveryAddress, string phoneNumber, string couponCode)
        {
            if (string.IsNullOrWhiteSpace(deliveryAddress) || string.IsNullOrWhiteSpace(phoneNumber))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ địa chỉ giao hàng và số điện thoại.";
                return RedirectToAction("Cart");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId từ Identity
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Bạn cần đăng nhập để đặt hàng.";
                return RedirectToAction("Cart");
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart");
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Cart");
            }

            // Lấy mã giảm giá từ TempData nếu không có mã mới
            if (string.IsNullOrEmpty(couponCode) && TempData.ContainsKey("AppliedCoupon"))
            {
                couponCode = TempData["AppliedCoupon"]?.ToString();
            }

            decimal total = cart.Sum(c => c.Price * c.Quantity);

            decimal discountAmount = 0;
            if (!string.IsNullOrEmpty(couponCode))
            {
                var coupon = _context.Coupons.FirstOrDefault(c => c.Code == couponCode && c.IsActive && c.ExpiryDate >= DateTime.Now);
                if (coupon != null)
                {
                    discountAmount = coupon.DiscountAmount;
                    TempData["AppliedCoupon"] = couponCode;
                }
                else
                {
                    TempData["Error"] = $"Mã coupon '{couponCode}' không hợp lệ hoặc đã hết hạn.";
                    return RedirectToAction("Cart");
                }
            }

            var order = new Orders
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                Status = "Chờ xác nhận",
                DeliveryAddress = deliveryAddress,
                PhoneNumber = phoneNumber,
                OrderItems = cart.Select(c => new OrderItems
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    Price = c.Price
                }).ToList()
            };

            order.CalculateTotalAmount(discountAmount);
            _context.Orders.Add(order);
            _context.SaveChanges();

            HttpContext.Session.Remove("Cart");
            TempData["Success"] = $"Đặt hàng thành công! Tổng cộng: {order.TotalAmount:N0} VND";
            return RedirectToAction("UserOrders", "ManageOrder");
        }

        // Action để hiển thị giỏ hàng
        public IActionResult Cart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart") ?? new List<OrderItems>();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> PayWithMoMo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId từ Identity
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Bạn cần đăng nhập để thanh toán.";
                return RedirectToAction("Cart");
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart");
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Cart");
            }

            var totalAmount = cart.Sum(c => c.Price * c.Quantity);

            var endpoint = "https://test-payment.momo.vn/v2/gateway/api/create";
            var partnerCode = "MOMO";
            var accessKey = "F8BBA842ECF85";
            var secretKey = "K951B6PE1waDMi640xX08PD3vg6EkVlz";
            var orderId = Guid.NewGuid().ToString();
            var requestId = Guid.NewGuid().ToString();
            var redirectUrl = Url.Action("Cart", "Cart", null, Request.Scheme);
            var ipnUrl = Url.Action("Cart", "Cart", null, Request.Scheme);
            var requestType = "captureWallet";

            var rawHash = $"accessKey={accessKey}&amount={totalAmount}&extraData=&ipnUrl={ipnUrl}&orderId={orderId}&orderInfo=Thanh toán đơn hàng&partnerCode={partnerCode}&redirectUrl={redirectUrl}&requestId={requestId}&requestType={requestType}";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
            var signature = BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(rawHash))).Replace("-", "").ToLower();

            var requestBody = new
            {
                partnerCode,
                accessKey,
                requestId,
                amount = totalAmount.ToString(),
                orderId,
                orderInfo = "Thanh toán đơn hàng",
                redirectUrl,
                ipnUrl,
                extraData = "",
                requestType,
                signature
            };

            using var client = new HttpClient();
            var response = await client.PostAsync(endpoint, new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json"));
            var responseContent = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<dynamic>(responseContent);

            if (result?.payUrl != null)
            {
                return Redirect(result.payUrl.ToString());
            }

            TempData["Error"] = "Không thể tạo liên kết thanh toán qua MoMo.";
            return RedirectToAction("Cart");
        }

        [HttpPost]
        public IActionResult PayWithBankCard(string stripeToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId từ Identity
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Bạn cần đăng nhập để thanh toán.";
                return RedirectToAction("Cart");
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart");
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Cart");
            }

            var totalAmount = cart.Sum(c => c.Price * c.Quantity) * 100; // Stripe yêu cầu số tiền tính bằng cents

            try
            {
                // Cấu hình API Key của Stripe
                StripeConfiguration.ApiKey = ""; // Thay bằng Secret Key hợp lệ

                // Tạo một thanh toán
                var options = new ChargeCreateOptions
                {
                    Amount = (long)totalAmount, // Số tiền (cents)
                    Currency = "vnd", // Đơn vị tiền tệ
                    Description = "Thanh toán đơn hàng qua thẻ ngân hàng",
                    Source = stripeToken, // Token từ Stripe.js
                };

                var service = new ChargeService();
                Charge charge = service.Create(options);

                if (charge.Status == "succeeded")
                {
                    // Lưu thông tin thanh toán vào cơ sở dữ liệu
                    var order = new Orders
                    {
                        UserId = userId,
                        OrderDate = DateTime.Now,
                        TotalAmount = cart.Sum(c => c.Price * c.Quantity),
                        Status = "Chờ xác nhận", // Đặt trạng thái mặc định là "Chờ xác nhận"
                        OrderItems = cart.Select(c => new OrderItems
                        {
                            ProductId = c.ProductId,
                            Quantity = c.Quantity,
                            Price = c.Price
                        }).ToList()
                    };

                    _context.Orders.Add(order);
                    _context.SaveChanges();

                    // Xóa giỏ hàng sau khi thanh toán thành công
                    HttpContext.Session.Remove("Cart");

                    TempData["Success"] = "Thanh toán bằng thẻ ngân hàng thành công!";
                    return RedirectToAction("Cart");
                }
                else
                {
                    TempData["Error"] = "Thanh toán không thành công. Vui lòng thử lại.";
                    return RedirectToAction("Cart");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi thanh toán: {ex.Message}";
                return RedirectToAction("Cart");
            }
        }

        [HttpPost]
        public IActionResult CreateCheckoutSession()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId từ Identity
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Bạn cần đăng nhập để thanh toán.";
                return RedirectToAction("Cart");
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart");
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Cart");
            }

            var domain = $"{Request.Scheme}://{Request.Host}";

            StripeConfiguration.ApiKey = "s"; // Đảm bảo Secret Key đúng

            var options = new Stripe.Checkout.SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = cart.Select(item => new Stripe.Checkout.SessionLineItemOptions
                {
                    PriceData = new Stripe.Checkout.SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Price * 100), // Stripe yêu cầu số tiền tính bằng cents
                        Currency = "vnd",
                        ProductData = new Stripe.Checkout.SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Product.Name,
                            Images = new List<string> { item.Product.ImageUrl }
                        }
                    },
                    Quantity = item.Quantity
                }).ToList(),
                Mode = "payment",
                SuccessUrl = $"{domain}/Cart/CheckoutSuccess",
                CancelUrl = $"{domain}/Cart/Cart"
            };

            var service = new Stripe.Checkout.SessionService();
            var session = service.Create(options);

            return Json(new { id = session.Id });
        }

        public IActionResult CheckoutSuccess()
        {
            TempData["Success"] = "Thanh toán thành công!";
            HttpContext.Session.Remove("Cart"); // Xóa giỏ hàng sau khi thanh toán thành công
            return RedirectToAction("Cart");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart") ?? new List<OrderItems>();

            var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
            if (cartItem != null)
            {
                cart.Remove(cartItem);
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return Json(new { success = true, message = "Sản phẩm đã được xóa khỏi giỏ hàng." });
        }

        [HttpPost]
        public IActionResult ApplyCoupon(string couponCode)
        {
            

            var coupon = _context.Coupons.FirstOrDefault(c => c.Code == couponCode && c.IsActive && c.ExpiryDate >= DateTime.Now);
            if (coupon == null)
            {
                return Json(new { success = false, message = "Mã coupon không hợp lệ hoặc đã hết hạn." });
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<OrderItems>>("Cart") ?? new List<OrderItems>();
            if (!cart.Any())
            {
                return Json(new { success = false, message = "Giỏ hàng của bạn đang trống." });
            }

            var total = cart.Sum(c => c.Price * c.Quantity);

            var discountedTotal = Math.Max(0, total - coupon.DiscountAmount);


            // Lưu mã giảm giá vào TempData
            TempData["AppliedCoupon"] = couponCode;

            return Json(new
            {
                success = true,
                discountedTotal = discountedTotal.ToString("N0"),
                discountAmount = Math.Min(coupon.DiscountAmount, total),
                message = $"Coupon đã được áp dụng! Bạn đã tiết kiệm {Math.Min(coupon.DiscountAmount, total):N0} VND."
            });
        }
    }
}