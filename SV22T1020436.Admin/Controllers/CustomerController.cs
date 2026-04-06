using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.Partner;

namespace SV22T1020436.Admin.Controllers
{
    /// <summary>
    /// Các chức năng quản lý khách hàng
    /// </summary>
    // [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class CustomerController : Controller
    {
        private const string CUSTOMER_SEARCH_INPUT = "CustomerSearchInput";

        /// <summary>
        /// Giao diện chính: Nhập điều kiện tìm kiếm và hiển thị kết quả
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CUSTOMER_SEARCH_INPUT);
            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = ""
                };
            }
            return View(input);
        }

        /// <summary>
        /// Thực hiện tìm kiếm khách hàng và trả về kết quả dạng phân trang
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            try
            {
                var result = await PartnerDataService.ListCustomersAsync(input);
                ApplicationContext.SetSessionData(CUSTOMER_SEARCH_INPUT, input);
                return View(result);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Giao diện bổ sung khách hàng mới
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung khách hàng";
            var model = new Customer()
            {
                CustomerID = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Giao diện cập nhật thông tin khách hàng
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                ViewBag.Title = "Cập nhật thông tin khách hàng";
                var model = await PartnerDataService.GetCustomerAsync(id);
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
        /// Lưu dữ liệu (Thêm mới hoặc Cập nhật)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveData(Customer data)
        {
            ViewBag.Title = data.CustomerID == 0 ? "Bổ sung khách hàng" : "Cập nhật thông tin khách hàng";

            try
            {
                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(data.CustomerName))
                    ModelState.AddModelError(nameof(data.CustomerName), "Vui lòng nhập tên của khách hàng");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập Email của khách hàng");
                else if (!(await PartnerDataService.ValidateCustomerEmailAsync(data.Email, data.CustomerID)))
                    ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng bởi khách hàng khác");

                if (string.IsNullOrWhiteSpace(data.Province))
                    ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn Tỉnh/Thành");

                // Chuẩn hóa dữ liệu chuỗi rỗng
                data.ContactName = data.ContactName ?? "";
                data.Phone = data.Phone ?? "";
                data.Address = data.Address ?? "";

                if (!ModelState.IsValid)
                {
                    return View("Edit", data);
                }

                // Lưu vào CSDL
                if (data.CustomerID == 0)
                {
                    await PartnerDataService.AddCustomerAsync(data);
                }
                else
                {
                    await PartnerDataService.UpdateCustomerAsync(data);
                }
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, vui lòng thử lại sau!");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await PartnerDataService.DeleteCustomerAsync(id);
                    return RedirectToAction("Index");
                }

                var model = await PartnerDataService.GetCustomerAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                // Kiểm tra khách hàng có dữ liệu liên quan (đơn hàng,...) không trước khi cho phép xóa
                ViewBag.AllowDelete = !(await PartnerDataService.IsUsedCustomerAsync(id));

                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        public IActionResult ChangePassword(int id)
        {
            // Placeholder cho chức năng đổi mật khẩu nếu khách hàng có tài khoản đăng nhập
            return View();
        }
    }
}