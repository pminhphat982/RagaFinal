using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Afrodite.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Afrodite.Controllers
{
    public class AccountController : Controller // Kế thừa từ Controller
    {
//____________________________________________________________________________________________________
        //Register Action Method <>
        private readonly UserManager<Users> userManager; // Quản lý người dùng
        private readonly SignInManager<Users> signInManager; // Quản lý đăng nhập

        // Constructor để khởi tạo UserManager và SignInManager
        public AccountController(UserManager<Users> userManager, SignInManager<Users> signInManager)
        {
            this.userManager = userManager; // Gán userManager
            this.signInManager = signInManager; // Gán signInManager
        }
//____________________________________________________________________________________________________
        [AllowAnonymous]
        [HttpGet] // Phương thức xử lý yêu cầu GET
        public IActionResult Register() // Trả về view đăng ký
        {
            return View(); // Trả về view mặc định
        }
//____________________________________________________________________________________________________
        [HttpPost] // Phương thức xử lý yêu cầu POST
        public async Task<IActionResult> Register(RegisterDto model) // Nhận model từ form đăng ký
        {
            var result = IdentityResult.Success; // Khởi tạo biến result

            if (ModelState.IsValid) // Kiểm tra tính hợp lệ của model
            {
                var user = new Users // Tạo đối tượng người dùng mới
                {
                    UserName = model.Email, // Sử dụng email làm tên người dùng
                    Email = model.Email, // Gán email
                };
                result = await userManager.CreateAsync(user, model.Password); // Tạo người dùng mới

                if (result.Succeeded) // Kiểm tra xem việc tạo người dùng có thành công không
                {
                    await signInManager.SignInAsync(user, isPersistent: false); // Đăng nhập người dùng
                    return RedirectToAction("index", "home"); // Chuyển hướng đến trang chính
                }
            }
//____________________________________________________________________________________________________
            // Nếu có lỗi, thêm lỗi vào ModelState
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description); // Thêm lỗi vào ModelState
            }

            return View(model); // Trả về view với model để hiển thị lỗi
        }
//____________________________________________________________________________________________________

            [AllowAnonymous]
            [HttpPost]
            [HttpGet]
        public async Task<IActionResult> IsEmailAvailable(string Email)
        {
            var user = await userManager.FindByEmailAsync(Email);
            if (user == null)
            {
                return Json(true);
            }
            else 
            {
                return Json($"Email{Email} is alredy in use.");
            }
        }

//____________________________________________________________________________________________________
        //Login Action Method <>
        [AllowAnonymous]
        [HttpGet] // Phương thức xử lý yêu cầu GET cho trang đăng nhập
        public IActionResult Login(string? ReturnUrl = null)
        { 
            ViewData["ReturnUrl"] = ReturnUrl;
            return View(); // Trả về view đăng nhập
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous] // Cho phép người dùng không đăng nhập truy cập vào phương thức này
        public async Task<IActionResult> Login(LoginDto model, string? ReturnUrl = null)
        {
        if (ModelState.IsValid)
        {
            // Gọi phương thức PasswordSignInAsync để xác thực thông tin đăng nhập
            var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false); 

            if (result.Succeeded) // Kiểm tra xem việc đăng nhập có thành công không
            {
                HttpContext.Session.Remove("Cart"); // Xóa session giỏ hàng khi đăng nhập
                if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                {
                    return Redirect(ReturnUrl);
                }
                else 
                {
                    //
                    return RedirectToAction("Index", "Home");
                }
            }
            if (result.RequiresTwoFactor) // Kiểm tra xem có yêu cầu xác thực hai yếu tố không
            {
                // Xử lý xác thực hai yếu tố
            }
            if (result.IsLockedOut) // Kiểm tra xem tài khoản có bị khóa không
            {
                // Xử lý tài khoản bị khóa
            }
            else 
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt."); // Thêm lỗi vào ModelState nếu thông tin đăng nhập không hợp lệ
                return View(model); // Trả về view đăng nhập với model để hiển thị lỗi
            }
            return View(model); // Trả về view đăng nhập với model nếu không có trường hợp nào khác được xử lý
        }
        return View(model); // Trả về view đăng nhập với model nếu ModelState không hợp lệ
        }

//____________________________________________________________________________________________________
        //Logout Action Method        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync(); // Đăng xuất người dùng
            HttpContext.Session.Remove("Cart"); // Xóa session giỏ hàng khi đăng xuất
            return RedirectToAction("Index", "Home"); // Chuyển hướng đến trang Index
        }

//____________________________________________________________________________________________________
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}



