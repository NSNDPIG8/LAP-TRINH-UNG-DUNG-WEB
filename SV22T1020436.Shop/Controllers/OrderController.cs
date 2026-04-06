using Microsoft.AspNetCore.Mvc;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Models.Sales;
using SV22T1020436.Models.Common;

namespace SV22T1020436.Shop.Controllers
{
    public class OrderController : BaseController
    {
        public OrderController(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
        }

        public async Task<IActionResult> Checkout()
        {
            try
            {
                var loginCheck = RequireLogin();
                if (loginCheck != null) return loginCheck;

                var cart = ShoppingCartHelper.GetShoppingCart();
                if (cart.Count == 0)
                    return RedirectToAction("Index", "Cart");

                int customerId = GetCurrentCustomerID();
                var customer = await PartnerDataService.GetCustomerAsync(customerId);
                ViewBag.Customer = customer;

                return View(cart);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("Index", "Cart");
            }
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string deliveryAddress, string deliveryProvince)
        {
            try
            {
                var loginCheck = RequireLogin();
                if (loginCheck != null) return loginCheck;

                var cart = ShoppingCartHelper.GetShoppingCart();
                if (cart.Count == 0)
                    return RedirectToAction("Index", "Cart");

                if (string.IsNullOrWhiteSpace(deliveryAddress))
                {
                    int customerId = GetCurrentCustomerID();
                    var customer = await PartnerDataService.GetCustomerAsync(customerId);
                    ViewBag.Customer = customer;
                    ViewBag.Error = "Vui lòng nhập địa chỉ giao hàng";
                    return View("Checkout", cart);
                }

                int customerIdForOrder = GetCurrentCustomerID();
                deliveryProvince = deliveryProvince ?? "";

                int orderId = await SalesDataService.AddOrderAsync(customerIdForOrder, deliveryAddress, deliveryProvince);

                foreach (var item in cart)
                {
                    var detail = new OrderDetail
                    {
                        OrderID = orderId,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    };
                    await SalesDataService.AddDetailAsync(detail);
                }

                ShoppingCartHelper.ClearCart();
                return RedirectToAction("OrderSuccess", new { orderId });
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra khi đặt hàng: {ex.Message}";
                var cart = ShoppingCartHelper.GetShoppingCart();
                int customerId = GetCurrentCustomerID();
                var customer = await PartnerDataService.GetCustomerAsync(customerId);
                ViewBag.Customer = customer;
                return View("Checkout", cart);
            }
        }

        public async Task<IActionResult> OrderSuccess(int orderId)
        {
            try
            {
                var loginCheck = RequireLogin();
                if (loginCheck != null) return loginCheck;

                var order = await SalesDataService.GetOrderByCustomerAsync(GetCurrentCustomerID(), orderId);
                if (order == null)
                    return RedirectToAction("Index", "Home");

                return View(order);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("MyOrders");
            }
        }

        public async Task<IActionResult> MyOrders(int page = 1)
        {
            try
            {
                var loginCheck = RequireLogin();
                if (loginCheck != null) return loginCheck;

                int customerId = GetCurrentCustomerID();
                int pageSize = 10;

                var input = new OrderSearchInput
                {
                    Page = page,
                    PageSize = pageSize,
                    Status = 0,
                    DateFrom = null,
                    DateTo = null
                };

                var orders = await SalesDataService.ListOrdersByCustomerAsync(customerId, input);
                return View(orders);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return View(new PaginationSearchResult<Order>());
            }
        }

        public async Task<IActionResult> OrderDetail(int id)
        {
            try
            {
                var loginCheck = RequireLogin();
                if (loginCheck != null) return loginCheck;

                var order = await SalesDataService.GetOrderByCustomerAsync(GetCurrentCustomerID(), id);
                if (order == null)
                    return RedirectToAction("MyOrders");

                ViewBag.OrderDetails = await SalesDataService.ListDetailsAsync(id);
                return View(order);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("MyOrders");
            }
        }
    }
}
