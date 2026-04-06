using Microsoft.AspNetCore.Mvc;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Models.Sales;

namespace SV22T1020436.Shop.Controllers
{
    public class CartController : BaseController
    {
        public CartController(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
        }

        public IActionResult Index()
        {
            try
            {
                var cart = ShoppingCartHelper.GetShoppingCart();
                return View(cart);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return View(new List<OrderDetailViewInfo>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            try
            {
                var product = await CatalogDataService.GetProductAsync(request.ProductId);
                if (product == null || !product.IsSelling)
                    return Json(new { success = false, message = "Sản phẩm không tồn tại" });

                var item = new OrderDetailViewInfo
                {
                    ProductID = request.ProductId,
                    ProductName = product.ProductName,
                    Unit = product.Unit,
                    Photo = product.Photo ?? "",
                    Quantity = request.Quantity,
                    SalePrice = product.Price
                };

                ShoppingCartHelper.AddItemToCart(item);
                return Json(new { success = true, cartCount = ShoppingCartHelper.GetCartItemCount() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Có lỗi xảy ra: {ex.Message}" });
            }
        }

        public class AddToCartRequest
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; } = 1;
        }
    

        [HttpPost]
        public IActionResult UpdateQuantity([FromBody] UpdateQuantityRequest request)
        {
            try
            {
                if (request.Quantity <= 0)
                {
                    ShoppingCartHelper.RemoveItemFromCart(request.ProductId);
                }
                else
                {
                    var item = ShoppingCartHelper.GetCartItem(request.ProductId);
                    if (item != null)
                        ShoppingCartHelper.UpdateCartItem(request.ProductId, request.Quantity, item.SalePrice);
                }
                return Json(new { success = true, cartTotal = ShoppingCartHelper.GetCartTotal() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Có lỗi xảy ra: {ex.Message}" });
            }
        }

        public class UpdateQuantityRequest
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }

        [HttpPost]
        public IActionResult RemoveItem([FromBody] RemoveItemRequest request)
        {
            try
            {
                ShoppingCartHelper.RemoveItemFromCart(request.ProductId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Có lỗi xảy ra: {ex.Message}" });
            }
        }

        public class RemoveItemRequest
        {
            public int ProductId { get; set; }
        }

        public IActionResult ClearCart()
        {
            try
            {
                ShoppingCartHelper.ClearCart();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
