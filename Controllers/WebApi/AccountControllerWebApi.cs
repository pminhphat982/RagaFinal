namespace Afrodite.Controllers.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountControllerWebApi : ControllerBase
    {
        private readonly UserManager<Users> userManager;
        private readonly SignInManager<Users> signInManager;

        public AccountControllerWebApi(UserManager<Users> userManager, SignInManager<Users> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        // Định nghĩa các phương thức API ở đây...
        [HttpGet("register")]
        public IActionResult GetRegister()
        {
            return Ok(); // Trả về 200 OK, không cần view
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var user = new Users
                {
                    UserName = model.Email,
                    Email = model.Email,
                };

                // Khai báo biến result và khởi tạo nó
                var result = await userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await signInManager.SignInAsync(user, isPersistent: false);
                    return Ok(new { message = "Registration successful" }); // Trả về thông điệp thành công
                }

                // Nếu có lỗi, thêm lỗi vào ModelState
                var errors = result.Errors.Select(e => e.Description);
                return BadRequest(new { errors }); // Trả về 400 Bad Request với lỗi
            }

            return BadRequest(ModelState); // Trả về 400 Bad Request nếu ModelState không hợp lệ
        }
        [HttpGet("is-email-available")]
        public async Task<IActionResult> IsEmailAvailable([FromQuery] string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Ok(new { available = true });
            }
            return Conflict(new { message = $"Email {email} is already in use." }); // Trả về 409 Conflict
        }
        [HttpGet("login")]
        public IActionResult GetLogin()
        {
            return Ok(); // Trả về 200 OK, không cần view
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (ModelState.IsValid)
            {
                var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    return Ok(new { message = "Login successful" }); // Trả về thông điệp thành công
                }
                return Unauthorized(new { message = "Invalid login attempt." }); // Trả về 401 Unauthorized
            }
            return BadRequest(ModelState); // Trả về 400 Bad Request nếu ModelState không hợp lệ
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return Ok(new { message = "Logout successful" }); // Trả về thông điệp thành công
        }
        [HttpGet("access-denied")]
        public IActionResult AccessDenied()
        {
            return Forbid(); // Trả về 403 Forbidden
        }
    }
}