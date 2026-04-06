using Microsoft.AspNetCore.Mvc;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Models.Partner;
using SV22T1020436.Shop.Models;

namespace SV22T1020436.Shop.Controllers
{
    public class AccountController : BaseController
    {
        public AccountController(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
        }

        public IActionResult Login()
        {
            if (IsCustomerLoggedIn())
                return RedirectToAction("Index", "Home");
            
            if (TempData["Success"] != null)
            {
                ViewBag.Success = TempData["Success"];
            }
            
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ email và mật khẩu";
                return View();
            }

            // Trim email
            email = email.Trim();

            try
            {
                var customer = await PartnerDataService.GetCustomerByEmailAsync(email);
                
                if (customer == null)
                {
                    ViewBag.Error = "Email không tồn tại trong hệ thống";
                    return View();
                }

                // Hash mật khẩu nhập vào
                string hashedPassword = CryptHelper.HashMD5(password);
                
                // Debug: Log ra console (chỉ dùng khi test)
                System.Diagnostics.Debug.WriteLine($"Email: {email}");
                System.Diagnostics.Debug.WriteLine($"Input Password Hash: {hashedPassword}");
                System.Diagnostics.Debug.WriteLine($"DB Password Hash: {customer.Password}");
                System.Diagnostics.Debug.WriteLine($"Match: {hashedPassword == customer.Password}");

                if (customer.Password != hashedPassword)
                {
                    ViewBag.Error = "Mật khẩu không đúng";
                    return View();
                }

                if (customer.IsLocked)
                {
                    ViewBag.Error = "Tài khoản đã bị khóa";
                    return View();
                }

                SetCustomerSession(customer.CustomerID, customer.CustomerName, customer.Email, customer.Photo);
                
                // Debug: Kiểm tra session đã được set chưa
                System.Diagnostics.Debug.WriteLine($"Session set - CustomerID: {HttpContext.Session.GetString("CustomerID")}");
                System.Diagnostics.Debug.WriteLine($"Session set - CustomerName: {HttpContext.Session.GetString("CustomerName")}");
                
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Lỗi đăng nhập: {ex.Message}";
                return View();
            }
        }

        public IActionResult Register()
        {
            if (IsCustomerLoggedIn())
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Customer model, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(model.CustomerName))
                ModelState.AddModelError(nameof(model.CustomerName), "Vui lòng nhập họ tên");
            if (string.IsNullOrWhiteSpace(model.Email))
                ModelState.AddModelError(nameof(model.Email), "Vui lòng nhập email");
            if (string.IsNullOrWhiteSpace(model.Password))
                ModelState.AddModelError(nameof(model.Password), "Vui lòng nhập mật khẩu");
            if (model.Password != confirmPassword)
                ModelState.AddModelError(nameof(confirmPassword), "Mật khẩu xác nhận không khớp");

            if (!ModelState.IsValid)
                return View(model);

            var existingCustomer = await PartnerDataService.GetCustomerByEmailAsync(model.Email);
            if (existingCustomer != null)
            {
                ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng");
                return View(model);
            }

            model.Password = CryptHelper.HashMD5(model.Password);
            model.ContactName = model.CustomerName;
            model.Province = null; // Cho phép null thay vì chuỗi rỗng
            model.Address = model.Address ?? "";
            model.Phone = model.Phone ?? "";
            model.IsLocked = false;

            try
            {
                int customerId = await PartnerDataService.AddCustomerAsync(model);
                TempData["Success"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập để tiếp tục.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                // Xử lý lỗi duplicate key hoặc lỗi database khác
                if (ex.Message.Contains("UNIQUE KEY") || ex.Message.Contains("duplicate"))
                {
                    ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng");
                }
                else
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra khi đăng ký. Vui lòng thử lại.");
                }
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            ClearCustomerSession();
            ShoppingCartHelper.ClearCart();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Profile()
        {
            try
            {
                var loginCheck = RequireLogin();
                if (loginCheck != null) return loginCheck;

                int customerId = GetCurrentCustomerID();
                var customer = await PartnerDataService.GetCustomerAsync(customerId);
                if (customer == null)
                    return RedirectToAction("Logout");

                return View(customer);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Profile(Customer model, IFormFile? photoFile)
        {
            try
            {
                var loginCheck = RequireLogin();
                if (loginCheck != null) return loginCheck;

                model.CustomerID = GetCurrentCustomerID();

                if (string.IsNullOrWhiteSpace(model.CustomerName))
                    ModelState.AddModelError(nameof(model.CustomerName), "Vui lòng nhập họ tên");
                if (string.IsNullOrWhiteSpace(model.Email))
                    ModelState.AddModelError(nameof(model.Email), "Vui lòng nhập email");

                if (!ModelState.IsValid)
                    return View(model);

                var oldData = await PartnerDataService.GetCustomerAsync(model.CustomerID);
                model.Password = oldData?.Password ?? "";
                model.ContactName = model.CustomerName;
                model.Province = string.IsNullOrWhiteSpace(model.Province) ? null : model.Province;
                model.Address = model.Address ?? "";
                model.Phone = model.Phone ?? "";

                // Xử lý upload ảnh
                if (photoFile != null && photoFile.Length > 0)
                {
                    // Kiểm tra định dạng file
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(photoFile.FileName).ToLower();
                    
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("", "Chỉ chấp nhận file ảnh JPG, PNG, GIF");
                        return View(model);
                    }

                    // Kiểm tra kích thước file (2MB)
                    if (photoFile.Length > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "Kích thước file không được vượt quá 2MB");
                        return View(model);
                    }

                    // Tạo tên file unique
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "customers");
                    
                    // Tạo thư mục nếu chưa có
                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);

                    // Lưu file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photoFile.CopyToAsync(stream);
                    }

                    // Xóa ảnh cũ nếu có
                    if (!string.IsNullOrEmpty(oldData?.Photo))
                    {
                        var oldFilePath = Path.Combine(uploadPath, oldData.Photo);
                        if (System.IO.File.Exists(oldFilePath))
                            System.IO.File.Delete(oldFilePath);
                    }

                    model.Photo = fileName;
                }
                else
                {
                    model.Photo = oldData?.Photo;
                }

                await PartnerDataService.UpdateCustomerAsync(model);
                SetCustomerSession(model.CustomerID, model.CustomerName, model.Email, model.Photo);

                ViewBag.Success = "Cập nhật thông tin thành công";
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return View(model);
            }
        }

        public IActionResult ChangePassword()
        {
            var loginCheck = RequireLogin();
            if (loginCheck != null) return loginCheck;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            try
            {
                var loginCheck = RequireLogin();
                if (loginCheck != null) return loginCheck;

                int customerId = GetCurrentCustomerID();
                var customer = await PartnerDataService.GetCustomerAsync(customerId);

                if (customer == null)
                    return RedirectToAction("Logout");

                if (customer.Password != CryptHelper.HashMD5(oldPassword))
                {
                    ViewBag.Error = "Mật khẩu cũ không đúng";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    ViewBag.Error = "Vui lòng nhập mật khẩu mới";
                    return View();
                }

                if (newPassword != confirmPassword)
                {
                    ViewBag.Error = "Mật khẩu xác nhận không khớp";
                    return View();
                }

                customer.Password = CryptHelper.HashMD5(newPassword);
                await PartnerDataService.UpdateCustomerAsync(customer);

                ViewBag.Success = "Đổi mật khẩu thành công";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return View();
            }
        }
    }
}
