using Microsoft.AspNetCore.Mvc;
using SV22T1020436.BusinessLayers;

namespace SV22T1020436.Admin.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserAccountService _userAccountService;

        public AccountController(IUserAccountService userAccountService)
        {
            _userAccountService = userAccountService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ email và mật khẩu.";
                ViewBag.Email = email; // Giữ lại email đã nhập
                return View();
            }

            var userAccount = await _userAccountService.Authenticate(email, password);

            if (userAccount != null)
            {
                // Lưu thông tin vào Session
                HttpContext.Session.SetString("UserId", userAccount.UserId);
                HttpContext.Session.SetString("UserName", userAccount.UserName);
                HttpContext.Session.SetString("DisplayName", userAccount.DisplayName);
                HttpContext.Session.SetString("Email", userAccount.Email);
                HttpContext.Session.SetString("Photo", userAccount.Photo ?? "nophoto.png");
                HttpContext.Session.SetString("RoleNames", userAccount.RoleNames);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Mật khẩu không chính xác. Vui lòng thử lại.";
            ViewBag.Email = email; // Giữ lại email đã nhập
            return View();
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ các trường mật khẩu.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp với mật khẩu mới.";
                return View();
            }

            bool success = await _userAccountService.ChangePassword(userId, oldPassword, newPassword);

            if (success)
            {
                HttpContext.Session.Clear(); // Đổi mật khẩu xong bắt đăng nhập lại
                return RedirectToAction("Login");
            }

            ViewBag.Error = "Mật khẩu cũ không chính xác hoặc có lỗi xảy ra.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string userName, string displayName, string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(displayName) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin đăng ký.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            if (password.Length < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự.";
                return View();
            }

            bool success = await _userAccountService.CreateUser(userName, displayName, email, password);
            if (success)
            {
                ViewBag.Message = "Đăng ký thành công! Vui lòng đăng nhập.";
                return View("Login"); // Chuyển sang view Login sau khi đăng ký thành công
            }

            ViewBag.Error = "Đăng ký thất bại. Email hoặc tên đăng nhập đã tồn tại.";
            return View();
        }
    }
}