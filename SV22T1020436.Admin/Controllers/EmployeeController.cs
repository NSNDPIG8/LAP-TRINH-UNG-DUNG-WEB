using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Admin.Models;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.HR;

namespace SV22T1020436.Admin.Controllers
{
    //[Authorize(Roles = $"{WebUserRoles.Administrator}")]
    public class EmployeeController : Controller
    {
        private const int PAGESIZE = 10;
        private const string EMPLOYEE_SEARCH_INPUT = "EmployeeSearchInput";

        /// <summary>
        /// Giao diện chính của quản lý nhân viên
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(EMPLOYEE_SEARCH_INPUT);
            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = ""
                };
            }
            return View(input);
        }

        /// <summary>
        /// Thực hiện tìm kiếm và trả về kết quả dạng phân trang
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            try
            {
                var result = await HRDataService.ListEmployeesAsync(input);
                ApplicationContext.SetSessionData(EMPLOYEE_SEARCH_INPUT, input);
                return View(result);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Giao diện bổ sung nhân viên mới
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhân viên";
            var model = new Employee()
            {
                EmployeeID = 0,
                IsWorking = true
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Giao diện cập nhật thông tin nhân viên
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                ViewBag.Title = "Cập nhật thông tin nhân viên";
                var model = await HRDataService.GetEmployeeAsync(id);
                if (model == null)
                    return RedirectToAction("Index");
                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Lưu dữ liệu nhân viên
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveData(Employee data)
        {
            ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung nhân viên" : "Cập nhật thông tin nhân viên";
            try
            {
                // Kiểm tra tính hợp lệ của dữ liệu
                if (string.IsNullOrWhiteSpace(data.FullName))
                    ModelState.AddModelError(nameof(data.FullName), "Vui lòng nhập họ tên nhân viên");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập email");
                else if (!(await HRDataService.ValidateEmployeeEmailAsync(data.Email, data.EmployeeID)))
                    ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng bởi nhân viên khác");

                // Chuẩn hóa dữ liệu chuỗi rỗng
                data.Address = data.Address ?? "";
                data.Phone = data.Phone ?? "";

                // Giữ lại ảnh cũ nếu không cập nhật ảnh mới
                if (data.EmployeeID > 0 && string.IsNullOrWhiteSpace(data.Photo))
                {
                    var oldData = await HRDataService.GetEmployeeAsync(data.EmployeeID);
                    data.Photo = oldData?.Photo;
                }

                if (!ModelState.IsValid)
                    return View("Edit", data);

                if (data.EmployeeID == 0)
                    await HRDataService.AddEmployeeAsync(data);
                else
                    await HRDataService.UpdateEmployeeAsync(data);

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, Vui lòng thử lại sau!");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xóa nhân viên
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await HRDataService.DeleteEmployeeAsync(id);
                    return RedirectToAction("Index");
                }

                var model = await HRDataService.GetEmployeeAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                // Kiểm tra nhân viên đã có dữ liệu liên quan (đơn hàng,...) chưa trước khi cho xóa
                ViewBag.AllowDelete = !(await HRDataService.IsUsedEmployeeAsync(id));
                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Giao diện đổi mật khẩu nhân viên
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ChangePassword(int id)
        {
            try
            {
                var employee = await HRDataService.GetEmployeeAsync(id);
                if (employee == null)
                    return RedirectToAction("Index");

                var model = new EmployeeChangePasswordViewModel
                {
                    Employee = employee
                };
                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Xử lý đổi mật khẩu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ChangePassword(int id, EmployeeChangePasswordViewModel model)
        {
            try
            {
                var employee = await HRDataService.GetEmployeeAsync(id);
                if (employee == null)
                    return RedirectToAction("Index");

                model.Employee = employee;

                if (string.IsNullOrWhiteSpace(model.NewPassword))
                    ModelState.AddModelError(nameof(model.NewPassword), "Vui lòng nhập mật khẩu mới");
                if (model.NewPassword != model.ConfirmPassword)
                    ModelState.AddModelError(nameof(model.ConfirmPassword), "Xác nhận mật khẩu không khớp");

                if (!ModelState.IsValid)
                    return View(model);

                // Hash mật khẩu và cập nhật vào CSDL
                var newHash = CryptHelper.HashMD5(model.NewPassword);
                bool ok = await HRDataService.SetEmployeePasswordAsync(id, newHash);
                if (!ok)
                {
                    ModelState.AddModelError("Error", "Không đổi được mật khẩu. Vui lòng thử lại.");
                    return View(model);
                }

                TempData["Message"] = "Đổi mật khẩu nhân viên thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ModelState.AddModelError("Error", "Lỗi khi đổi mật khẩu");
                return View(model);
            }
        }

        /// <summary>
        /// Giao diện phân quyền cho nhân viên
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ChangeRole(int id)
        {
            try
            {
                var employee = await HRDataService.GetEmployeeAsync(id);
                if (employee == null)
                    return RedirectToAction("Index");

                var roleNames = await HRDataService.GetEmployeeRoleNamesAsync(id) ?? string.Empty;
                var selectedRoles = roleNames
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

                var model = new EmployeeRoleViewModel
                {
                    Employee = employee,
                    SelectedRoles = selectedRoles
                };

                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Xử lý cập nhật danh sách quyền
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ChangeRole(int id, EmployeeRoleViewModel model)
        {
            try
            {
                var employee = await HRDataService.GetEmployeeAsync(id);
                if (employee == null)
                    return RedirectToAction("Index");

                // Chỉ cho phép các role hợp lệ
                var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    WebUserRoles.Administrator,
                    WebUserRoles.DataManager,
                    WebUserRoles.Sales
                };

                var roles = (model.SelectedRoles ?? new List<string>())
                    .Where(r => !string.IsNullOrWhiteSpace(r))
                    .Select(r => r.Trim())
                    .Where(r => allowed.Contains(r))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var roleNames = string.Join(",", roles);
                await HRDataService.UpdateEmployeeRoleNamesAsync(id, roleNames);

                return RedirectToAction(nameof(ChangeRole), new { id });
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }
    }
}