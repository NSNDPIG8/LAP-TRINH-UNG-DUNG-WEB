using Microsoft.AspNetCore.Mvc;

namespace SV22T1020436.Shop.Controllers
{
    /// <summary>
    /// Controller cơ sở cho Shop
    /// </summary>
    public class BaseController : Controller
    {
        protected readonly IHttpContextAccessor _httpContextAccessor;

        public BaseController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected bool IsCustomerLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("CustomerID"));
        }

        protected int GetCurrentCustomerID()
        {
            var id = HttpContext.Session.GetString("CustomerID");
            return int.TryParse(id, out int result) ? result : 0;
        }

        protected string GetCurrentCustomerName()
        {
            return HttpContext.Session.GetString("CustomerName") ?? "";
        }

        protected string GetCurrentCustomerEmail()
        {
            return HttpContext.Session.GetString("CustomerEmail") ?? "";
        }

        protected string GetCurrentCustomerPhoto()
        {
            return HttpContext.Session.GetString("CustomerPhoto") ?? "";
        }

        protected IActionResult? RequireLogin()
        {
            if (!IsCustomerLoggedIn())
                return RedirectToAction("Login", "Account");
            return null;
        }

        protected void SetCustomerSession(int customerID, string customerName, string email, string? photo = null)
        {
            HttpContext.Session.SetString("CustomerID", customerID.ToString());
            HttpContext.Session.SetString("CustomerName", customerName);
            HttpContext.Session.SetString("CustomerEmail", email);
            HttpContext.Session.SetString("CustomerPhoto", photo ?? "");
        }

        protected void ClearCustomerSession()
        {
            HttpContext.Session.Remove("CustomerID");
            HttpContext.Session.Remove("CustomerName");
            HttpContext.Session.Remove("CustomerEmail");
            HttpContext.Session.Remove("CustomerPhoto");
        }
    }
}
