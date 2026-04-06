using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SV22T1020436.Admin;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Models.Catalog;

namespace SV22T1020436.Admin.Controllers
{
    //[Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class ProductController : Controller
    {
        private const int PAGESIZE = 10;
        private const string PRODUCT_SEARCH_INPUT = "ProductSearchInput";

        /// <summary>
        /// Đường dẫn vật lý tới wwwroot/images/products (không dùng GetCurrentDirectory — cwd có thể sai khi chạy IIS/dotnet).
        /// </summary>
        private static string GetProductImagesUploadFolder()
        {
            string webRoot = ApplicationContext.WWWRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
                webRoot = Path.Combine(ApplicationContext.ApplicationRootPath, "wwwroot");
            return Path.Combine(webRoot, "images", "products");
        }

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH_INPUT);
            if (input == null)
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };

            return View(input);
        }

        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(PRODUCT_SEARCH_INPUT, input);
            return View(result);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.ProductID = id;
            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);
            return View(model);
        }
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung mặt hàng";
            var model = new Product()
            {
                ProductID = 0,
                IsSelling = true,
                Price = 0
            };
            ViewBag.ProductID = 0;
            ViewBag.ProductAttributes = new List<ProductAttribute>();
            ViewBag.ProductPhotos = new List<ProductPhoto>();
            return View("Edit", model);
        }
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin mặt hàng";
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            ViewBag.ProductID = id;
            ViewBag.ProductAttributes = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.ProductPhotos = await CatalogDataService.ListPhotosAsync(id);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Product data, IFormFile? uploadPhoto)
        {
            ViewBag.Title = data.ProductID == 0 ? "Bổ sung mặt hàng" : "Cập nhật thông tin mặt hàng";
            try
            {
                if (string.IsNullOrWhiteSpace(data.ProductName))
                    ModelState.AddModelError(nameof(data.ProductName), "Vui lòng nhập tên mặt hàng");
                if (data.CategoryID is null or <= 0)
                    ModelState.AddModelError(nameof(data.CategoryID), "Vui lòng chọn loại hàng");
                if (data.SupplierID is null or <= 0)
                    ModelState.AddModelError(nameof(data.SupplierID), "Vui lòng chọn nhà cung cấp");
                if (string.IsNullOrWhiteSpace(data.Unit))
                    ModelState.AddModelError(nameof(data.Unit), "Vui lòng nhập đơn vị tính");
                if (data.Price < 0)
                    ModelState.AddModelError(nameof(data.Price), "Giá bán không hợp lệ");

                if (string.IsNullOrEmpty(data.ProductDescription))
                    data.ProductDescription = "";

                // Xử lý upload ảnh
                if (uploadPhoto != null && uploadPhoto.Length > 0)
                {
                    string fileName = $"{DateTime.Now.Ticks}{Path.GetExtension(uploadPhoto.FileName)}";
                    string uploadFolder = GetProductImagesUploadFolder();
                    
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);
                    
                    string filePath = Path.Combine(uploadFolder, fileName);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }
                    
                    data.Photo = fileName;
                }
                else if (data.ProductID > 0 && string.IsNullOrWhiteSpace(data.Photo))
                {
                    var oldData = await CatalogDataService.GetProductAsync(data.ProductID);
                    data.Photo = oldData?.Photo;
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.ProductID = data.ProductID;
                    ViewBag.ProductAttributes = data.ProductID > 0 ? await CatalogDataService.ListAttributesAsync(data.ProductID) : new List<ProductAttribute>();
                    ViewBag.ProductPhotos = data.ProductID > 0 ? await CatalogDataService.ListPhotosAsync(data.ProductID) : new List<ProductPhoto>();
                    return View("Edit", data);
                }

                if (data.ProductID == 0)
                    await CatalogDataService.AddProductAsync(data);
                else
                    await CatalogDataService.UpdateProductAsync(data);

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, Vui lòng thử lại sau!");
                ViewBag.ProductID = data.ProductID;
                ViewBag.ProductAttributes = data.ProductID > 0 ? await CatalogDataService.ListAttributesAsync(data.ProductID) : new List<ProductAttribute>();
                ViewBag.ProductPhotos = data.ProductID > 0 ? await CatalogDataService.ListPhotosAsync(data.ProductID) : new List<ProductPhoto>();
                return View("Edit", data);
            }
        }
        /// <summary>
        /// Hiển thị danh sách các thuộc tính của mặt hàng
        /// </summary>
        /// <param name="id"> Mã mặt hàng cần lấy thuộc tính</param> 
        /// <returns></returns>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteProductAsync(id);
                return RedirectToAction("Index");
            }

            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await CatalogDataService.IsUsedProductAsync(id));
            return View(model);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> ListAttributes(int id) 
        { 
            var data = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.ProductID = id;
            return View(data); 
        }

        public IActionResult CreateAttribute(int id)
        {
            if (id <= 0)
            {
                TempData["Message"] = "Vui lòng lưu mặt hàng (có mã sản phẩm) trước khi thêm thuộc tính.";
                return RedirectToAction("Create");
            }
            var model = new ProductAttribute()
            {
                ProductID = id,
                DisplayOrder = 1
            };
            return View("EditAttribute", model);
        }   
        /// <summary>
        /// Cập nhật một thuốc tính cho mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng có thuộc tính cần cập nhật</param>
        /// <param name="attributeId">Mã thuộc tính cần cập nhật</param>
        /// 
        /// 
        /// 
        /// 
        /// <returns></returns>        
        public async Task<IActionResult> EditAttribute(int id, long attributeId)
        {
            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            if (model == null || model.ProductID != id)
                return RedirectToAction("Edit", new { id });

            return View("EditAttribute", model); 
        }    

        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            if (string.IsNullOrWhiteSpace(data.AttributeName))
                ModelState.AddModelError(nameof(data.AttributeName), "Vui lòng nhập tên thuộc tính");
            if (string.IsNullOrWhiteSpace(data.AttributeValue))
                ModelState.AddModelError(nameof(data.AttributeValue), "Vui lòng nhập giá trị thuộc tính");
            if (data.DisplayOrder < 1)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Thứ tự hiển thị phải lớn hơn 0");
            if (data.ProductID <= 0)
                ModelState.AddModelError(nameof(data.ProductID), "Mã mặt hàng không hợp lệ. Hãy lưu mặt hàng trước khi thêm thuộc tính.");
            else if (await CatalogDataService.GetProductAsync(data.ProductID) == null)
                ModelState.AddModelError(nameof(data.ProductID), "Mặt hàng không tồn tại trong CSDL.");

            if (!ModelState.IsValid)
                return View("EditAttribute", data);

            try
            {
                if (data.AttributeID == 0)
                    await CatalogDataService.AddAttributeAsync(data);
                else
                    await CatalogDataService.UpdateAttributeAsync(data);

                return RedirectToAction("Edit", new { id = data.ProductID });
            }
            catch (SqlException)
            {
                ModelState.AddModelError("Error", "Không lưu được thuộc tính (ràng buộc CSDL hoặc mặt hàng không tồn tại).");
                return View("EditAttribute", data);
            }
        }
        /// <summary>
        /// Xóa một thuộc tính của mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng có thuộc tính cần xóa</param>
        /// <param name="attributeId">Mã thuộc tính muốn xóa</param>
        /// <returns></returns>        
        public async Task<IActionResult> DeleteAttribute(int id, long attributeId)
        {
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteAttributeAsync(attributeId);
                return RedirectToAction("Edit", new { id });
            }

            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            if (model == null || model.ProductID != id)
                return RedirectToAction("Edit", new { id });

            return View("DeleteListAttributes", model);
        }
           
        public async Task<IActionResult> ListPhotos(int id)
        {
            var data = await CatalogDataService.ListPhotosAsync(id);
            ViewBag.ProductID = id;
            return View(data);
        }
        /// <summary>
        /// Bổ sung ảnh của mặt hàng
        /// </summary>
        /// <param name="id">Mã mặt hàng cần bổ sung</param>
        /// <returns></returns>
        public IActionResult CreatePhoto(int id)
        {
            if (id <= 0)
            {
                TempData["Message"] = "Vui lòng lưu mặt hàng (có mã sản phẩm) trước khi thêm ảnh.";
                return RedirectToAction("Create");
            }
            var model = new ProductPhoto()
            {
                ProductID = id,
                DisplayOrder = 1,
                Description = string.Empty
            };
            return View("EditPhoto", model); 
        }
        /// <summary>
        /// Cập nhật ảnh của mặt hàng
        /// </summary>
        /// <param name="id"> Mã mặt hàng có ảnh cần cập nhật</param>
        /// <returns></returns>
        public async Task<IActionResult> EditPhoto(int id, long photoId)
        {
            var model = await CatalogDataService.GetPhotoAsync(photoId);
            if (model == null || model.ProductID != id)
                return RedirectToAction("Edit", new { id });

            return View("EditPhoto", model);
        }

        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            // Xóa lỗi validation mặc định cho Photo vì sẽ validate thủ công sau khi xử lý upload
            ModelState.Remove(nameof(data.Photo));

            // Cột Description trong DB không cho NULL
            data.Description = string.IsNullOrWhiteSpace(data.Description) ? string.Empty : data.Description.Trim();

            // Xử lý upload ảnh TRƯỚC KHI validate
            if (uploadPhoto != null && uploadPhoto.Length > 0)
            {
                string fileName = $"{DateTime.Now.Ticks}{Path.GetExtension(uploadPhoto.FileName)}";
                string uploadFolder = GetProductImagesUploadFolder();

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await uploadPhoto.CopyToAsync(stream);
                }

                data.Photo = fileName;
            }
            else if (data.PhotoID > 0 && string.IsNullOrWhiteSpace(data.Photo))
            {
                // Giữ nguyên ảnh cũ nếu không upload ảnh mới
                var oldData = await CatalogDataService.GetPhotoAsync(data.PhotoID);
                if (oldData != null)
                    data.Photo = oldData.Photo;
            }

            // Validation SAU KHI xử lý upload
            if (string.IsNullOrWhiteSpace(data.Photo))
                ModelState.AddModelError("uploadPhoto", "Vui lòng chọn ảnh");
            if (data.DisplayOrder < 1)
                ModelState.AddModelError(nameof(data.DisplayOrder), "Thứ tự hiển thị phải lớn hơn 0");
            if (data.ProductID <= 0)
                ModelState.AddModelError(nameof(data.ProductID), "Mã mặt hàng không hợp lệ. Hãy lưu mặt hàng trước khi thêm ảnh.");
            else if (await CatalogDataService.GetProductAsync(data.ProductID) == null)
                ModelState.AddModelError(nameof(data.ProductID), "Mặt hàng không tồn tại trong CSDL.");

            if (!ModelState.IsValid)
            {
                ViewBag.ProductID = data.ProductID;
                return View("EditPhoto", data);
            }

            try
            {
                if (data.PhotoID == 0)
                {
                    long newPhotoId = await CatalogDataService.AddPhotoAsync(data);
                    TempData["Message"] = $"Đã thêm ảnh thành công (ID: {newPhotoId})";
                }
                else
                {
                    await CatalogDataService.UpdatePhotoAsync(data);
                    TempData["Message"] = "Đã cập nhật ảnh thành công";
                }

                return RedirectToAction(nameof(Edit), new { id = data.ProductID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", $"Lỗi khi lưu ảnh: {ex.Message}");
                ViewBag.ProductID = data.ProductID;
                return View("EditPhoto", data);
            }
        }
        /// <summary>
        /// Xóa một ảnh của mặt hàng
        /// </summary>
        /// <param name="id"> Mã mặt hàng có ảnh cần xóa</param>
        /// <param name="photoId"> Mã ảnh cần xóa</param>
        /// <returns></returns>
        public async Task<IActionResult> DeletePhoto(int id, long photoId)
        {
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeletePhotoAsync(photoId);
                return RedirectToAction("Edit", new { id });
            }

            var model = await CatalogDataService.GetPhotoAsync(photoId);
            if (model == null || model.ProductID != id)
                return RedirectToAction("Edit", new { id });

            return View(model);
        }
    }
}