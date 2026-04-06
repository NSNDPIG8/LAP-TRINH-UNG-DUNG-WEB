using Microsoft.AspNetCore.Mvc;
using SV22T1020436.Shop.Models;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Models.Catalog;
using SV22T1020436.Models.Common;
using System.Diagnostics;

namespace SV22T1020436.Shop.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
        }

        public async Task<IActionResult> Index(int page = 1, string search = "", int categoryId = 0, decimal minPrice = 0, decimal maxPrice = 0)
        {
            try
            {
                int pageSize = 12;
                var input = new ProductSearchInput
                {
                    Page = page,
                    PageSize = pageSize,
                    SearchValue = search,
                    CategoryID = categoryId,
                    SupplierID = 0,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice
                };

                var products = await CatalogDataService.ListProductsAsync(input);
                
                var categoryInput = new PaginationSearchInput { Page = 1, PageSize = 0, SearchValue = "" };
                var categories = await CatalogDataService.ListCategoriesAsync(categoryInput);
                ViewBag.Categories = categories.DataItems;
                ViewBag.Search = search;
                ViewBag.CategoryId = categoryId;
                ViewBag.MinPrice = minPrice;
                ViewBag.MaxPrice = maxPrice;
                
                return View(products);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return View(new PaginationSearchResult<Product>());
            }
        }

        public async Task<IActionResult> ProductDetail(int id)
        {
            try
            {
                var product = await CatalogDataService.GetProductAsync(id);
                if (product == null)
                    return RedirectToAction("Index");

                ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);
                ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);
                
                // Lấy thông tin Category
                if (product.CategoryID.HasValue && product.CategoryID.Value > 0)
                {
                    ViewBag.Category = await CatalogDataService.GetCategoryAsync(product.CategoryID.Value);
                }
                
                // Lấy thông tin Supplier
                if (product.SupplierID.HasValue && product.SupplierID.Value > 0)
                {
                    ViewBag.Supplier = await PartnerDataService.GetSupplierAsync(product.SupplierID.Value);
                }
                
                return View(product);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
