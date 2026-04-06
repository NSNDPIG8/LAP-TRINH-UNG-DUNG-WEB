using Microsoft.AspNetCore.Mvc;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Models.Catalog;
using SV22T1020436.Models.Sales;

namespace SV22T1020436.Admin.Controllers
{
    public class OrderController : Controller
    {
        private const int PAGESIZE = 10;
        private const string ORDER_SEARCH = "OrderSearchInput";
        private const string SEARCH_PRODUCT = "SearchProductToSale";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH);
            if (input == null)
            {
                input = new OrderSearchInput() { Page = 1, PageSize = PAGESIZE, SearchValue = "", Status = (OrderStatusEnum)0, DateFrom = null, DateTo = null };
            }
            return View(input);
        }

        [HttpPost]
        public IActionResult Search(OrderSearchInput input)
        {
            if (input == null) input = new OrderSearchInput() { Page = 1, PageSize = PAGESIZE, SearchValue = "", Status = (OrderStatusEnum)0 };
            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize <= 0) input.PageSize = PAGESIZE;
            input.SearchValue = input.SearchValue ?? "";
            ApplicationContext.SetSessionData(ORDER_SEARCH, input);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> SearchResult(int page = 1, string searchValue = "", OrderStatusEnum status = (OrderStatusEnum)0, string dateFrom = "", string dateTo = "")
        {
            try
            {
                var input = ApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH);
                if (input == null) input = new OrderSearchInput();
                input.Page = page;
                if (input.PageSize <= 0) input.PageSize = PAGESIZE;
                input.SearchValue = searchValue ?? "";
                input.Status = status;
                input.DateFrom = ParseDateString(dateFrom);
                input.DateTo = ParseDateString(dateTo);
                ApplicationContext.SetSessionData(ORDER_SEARCH, input);
                var result = await SalesDataService.ListOrdersAsync(input);
                return View(result);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var data = await SalesDataService.GetOrderAsync(id);
                if (data == null) return RedirectToAction("Index");
                ViewBag.OrderDetails = await SalesDataService.ListDetailsAsync(id);
                return View(data);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        public IActionResult Create()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT);
            if (input == null) input = new ProductSearchInput() { Page = 1, PageSize = 3, SearchValue = "", CategoryID = 0, SupplierID = 0, MinPrice = 0, MaxPrice = 0 };
            return View(input);
        }

        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            try
            {
                if (input == null) input = new ProductSearchInput() { Page = 1, PageSize = 3, SearchValue = "", CategoryID = 0, SupplierID = 0, MinPrice = 0, MaxPrice = 0 };
                if (input.Page <= 0) input.Page = 1;
                if (input.PageSize <= 0) input.PageSize = 3;
                input.SearchValue = input.SearchValue ?? "";
                var result = await CatalogDataService.ListProductsAsync(input);
                ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
                return View(result);
            }
            catch (Exception)
            {
                return RedirectToAction("Create");
            }
        }

        public IActionResult ShowCart()
        {
            return View(ShoppingCartHelper.GetShoppingCart());
        }

        [HttpPost]
        public async Task<IActionResult> AddCartItem(int productId = 0, int quantity = 0, decimal price = 0)
        {
            try
            {
                if (productId <= 0) return Json(new ApiResult(0, "Ma mat hang khong hop le"));
                if (quantity <= 0) return Json(new ApiResult(0, "So luong phai lon hon 0"));
                if (price < 0) return Json(new ApiResult(0, "Gia ban khong hop le"));
                var product = await CatalogDataService.GetProductAsync(productId);
                if (product == null) return Json(new ApiResult(0, "Mat hang khong ton tai"));
                if (!product.IsSelling) return Json(new ApiResult(0, "Mat hang nay da ngung ban"));
                ShoppingCartHelper.AddItemToCart(new OrderDetailViewInfo() { ProductID = productId, ProductName = product.ProductName, Unit = product.Unit ?? "", Photo = product.Photo ?? "", Quantity = quantity, SalePrice = price });
                return Json(new ApiResult(1, ""));
            }
            catch (Exception)
            {
                return Json(new ApiResult(0, "Loi khi them vao gio hang"));
            }
        }

        public IActionResult EditCartItem(int productId)
        {
            return PartialView(ShoppingCartHelper.GetCartItem(productId));
        }

        [HttpPost]
        public IActionResult UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            if (productID <= 0) return Json(new ApiResult(0, "Ma mat hang khong hop le"));
            if (quantity <= 0) return Json(new ApiResult(0, "So luong phai lon hon 0"));
            if (salePrice < 0) return Json(new ApiResult(0, "Gia ban khong hop le"));
            ShoppingCartHelper.UpdateCartItem(productID, quantity, salePrice);
            return Json(new ApiResult(1, ""));
        }

        [HttpPost]
        public IActionResult DeleteCartItem(int productId)
        {
            ShoppingCartHelper.RemoveItemFromCart(productId);
            return Json(new ApiResult(1, ""));
        }

        [HttpGet]
        public IActionResult DeleteCartItemConfirm(int productId)
        {
            ViewBag.ProductID = productId;
            return PartialView("DeleteCartItem");
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            ShoppingCartHelper.ClearCart();
            return Json(new ApiResult(1, ""));
        }

        [HttpGet]
        public IActionResult ClearCartConfirm()
        {
            return PartialView("ClearCart");
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(int customerID = 0, string province = "", string address = "")
        {
            var cart = ShoppingCartHelper.GetShoppingCart();
            if (cart == null || cart.Count == 0) return Json(new ApiResult(0, "Gio hang dang trong"));
            if (string.IsNullOrWhiteSpace(province)) return Json(new ApiResult(0, "Vui long chon tinh/thanh"));
            if (string.IsNullOrWhiteSpace(address)) return Json(new ApiResult(0, "Vui long nhap dia chi"));
            try
            {
                int orderID = await SalesDataService.AddOrderAsync(customerID, address, province);
                foreach (var item in cart)
                    await SalesDataService.AddDetailAsync(new OrderDetail() { OrderID = orderID, ProductID = item.ProductID, Quantity = item.Quantity, SalePrice = item.SalePrice });
                ShoppingCartHelper.ClearCart();
                return Json(new ApiResult(orderID, ""));
            }
            catch (Exception) { return Json(new ApiResult(0, "Loi khi tao don hang")); }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var data = await SalesDataService.GetOrderAsync(id);
                if (data == null) return RedirectToAction("Index");
                return View(data);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string returnUrl = "")
        {
            try
            {
                await SalesDataService.DeleteOrderAsync(id);
                if (!string.IsNullOrWhiteSpace(returnUrl)) return Redirect(returnUrl);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return Json(new ApiResult(0, "Lỗi khi xóa"));
            }
        }

        [HttpGet] public IActionResult Accept(int id) { return PartialView(); }
        [HttpPost] public async Task<IActionResult> Accept(int id, string c = "") { try { await SalesDataService.AcceptOrderAsync(id, 1); return RedirectToAction("Detail", new { id }); } catch { return RedirectToAction("Index"); } }

        [HttpGet] public IActionResult Cancel(int id) { return PartialView(); }
        [HttpPost] public async Task<IActionResult> CancelConfirm(int id) { try { await SalesDataService.CancelOrderAsync(id); return RedirectToAction("Detail", new { id }); } catch { return RedirectToAction("Index"); } }

        [HttpGet] public IActionResult Reject(int id) { return PartialView(); }
        [HttpPost] public async Task<IActionResult> RejectConfirm(int id) { try { await SalesDataService.RejectOrderAsync(id, 1); return RedirectToAction("Detail", new { id }); } catch { return RedirectToAction("Index"); } }

        [HttpGet] public IActionResult Finish(int id) { return PartialView(); }
        [HttpPost] public async Task<IActionResult> FinishConfirm(int id) { try { await SalesDataService.CompleteOrderAsync(id); return RedirectToAction("Detail", new { id }); } catch { return RedirectToAction("Index"); } }

        [HttpGet] public IActionResult Shipping(int id) { return PartialView(); }
        [HttpPost] public async Task<IActionResult> ShippingConfirm(int id, int shipperID) { try { await SalesDataService.ShipOrderAsync(id, shipperID); return RedirectToAction("Detail", new { id }); } catch { return RedirectToAction("Index"); } }

        private DateTime? ParseDateString(string s) { if (string.IsNullOrWhiteSpace(s)) return null; if (DateTime.TryParse(s, out var r)) return r; return null; }
    }
}