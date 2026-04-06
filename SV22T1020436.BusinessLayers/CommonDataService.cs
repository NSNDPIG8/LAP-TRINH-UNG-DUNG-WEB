using SV22T1020436.Models;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.Partner;
using SV22T1020436.Models.DataDictionary;

namespace SV22T1020436.BusinessLayers
{
    /// <summary>
    /// Lớp cung cấp các dịch vụ dữ liệu chung (Business Logic Layer).
    /// Dùng sync API để tương thích với Admin, gọi PartnerDataService và DictionaryDataService.
    /// </summary>
    public class CommonDataService
    {
        // =====================================================================
        // CÁC DỊCH VỤ LIÊN QUAN ĐẾN NHÀ CUNG CẤP (SUPPLIER)
        // =====================================================================

        public static List<Models.Supplier> ListOfSuppliers(out int rowCount, int page, int pageSize, string searchValue)
        {
            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = pageSize,
                SearchValue = searchValue ?? ""
            };
            var result = PartnerDataService.ListSuppliersAsync(input).GetAwaiter().GetResult();
            rowCount = result.RowCount;
            return result.DataItems.Select(s => new Models.Supplier
            {
                SupplierId = s.SupplierID,
                SupplierName = s.SupplierName,
                ContactName = s.ContactName,
                Province = s.Province ?? "",
                Address = s.Address ?? "",
                Phone = s.Phone ?? "",
                Email = s.Email ?? ""
            }).ToList();
        }

        public static Models.Supplier? GetSupplier(int id)
        {
            var s = PartnerDataService.GetSupplierAsync(id).GetAwaiter().GetResult();
            if (s == null) return null;
            return new Models.Supplier
            {
                SupplierId = s.SupplierID,
                SupplierName = s.SupplierName,
                ContactName = s.ContactName,
                Province = s.Province ?? "",
                Address = s.Address ?? "",
                Phone = s.Phone ?? "",
                Email = s.Email ?? ""
            };
        }

        public static int AddSupplier(Models.Supplier data)
        {
            var p = new SV22T1020436.Models.Partner.Supplier
            {
                SupplierName = data.SupplierName,
                ContactName = data.ContactName,
                Province = data.Province,
                Address = data.Address,
                Phone = data.Phone,
                Email = data.Email
            };
            return PartnerDataService.AddSupplierAsync(p).GetAwaiter().GetResult();
        }

        public static bool UpdateSupplier(Models.Supplier data)
        {
            var p = new SV22T1020436.Models.Partner.Supplier
            {
                SupplierID = data.SupplierId,
                SupplierName = data.SupplierName,
                ContactName = data.ContactName,
                Province = data.Province,
                Address = data.Address,
                Phone = data.Phone,
                Email = data.Email
            };
            return PartnerDataService.UpdateSupplierAsync(p).GetAwaiter().GetResult();
        }

        public static bool DeleteSupplier(int id)
        {
            return PartnerDataService.DeleteSupplierAsync(id).GetAwaiter().GetResult();
        }

        // =====================================================================
        // CÁC DỊCH VỤ LIÊN QUAN ĐẾN KHÁCH HÀNG (CUSTOMER)
        // =====================================================================

        public static List<Models.Customer> ListOfCustomers(out int rowCount, int page, int pageSize, string searchValue)
        {
            var input = new PaginationSearchInput
            {
                Page = page,
                PageSize = pageSize,
                SearchValue = searchValue ?? ""
            };
            var result = PartnerDataService.ListCustomersAsync(input).GetAwaiter().GetResult();
            rowCount = result.RowCount;
            return result.DataItems.Select(c => new Models.Customer
            {
                CustomerId = c.CustomerID,
                CustomerName = c.CustomerName,
                ContactName = c.ContactName,
                Province = c.Province ?? "",
                Address = c.Address ?? "",
                Phone = c.Phone ?? "",
                Email = c.Email,
                IsLocked = c.IsLocked
            }).ToList();
        }

        public static Models.Customer? GetCustomer(int id)
        {
            var c = PartnerDataService.GetCustomerAsync(id).GetAwaiter().GetResult();
            if (c == null) return null;
            return new Models.Customer
            {
                CustomerId = c.CustomerID,
                CustomerName = c.CustomerName,
                ContactName = c.ContactName,
                Province = c.Province ?? "",
                Address = c.Address ?? "",
                Phone = c.Phone ?? "",
                Email = c.Email,
                IsLocked = c.IsLocked
            };
        }

        public static int AddCustomer(Models.Customer data)
        {
            var p = new SV22T1020436.Models.Partner.Customer
            {
                CustomerName = data.CustomerName,
                ContactName = data.ContactName,
                Province = data.Province,
                Address = data.Address,
                Phone = data.Phone,
                Email = data.Email,
                IsLocked = data.IsLocked
            };
            return PartnerDataService.AddCustomerAsync(p).GetAwaiter().GetResult();
        }

        public static bool UpdateCustomer(Models.Customer data)
        {
            var p = new SV22T1020436.Models.Partner.Customer
            {
                CustomerID = data.CustomerId,
                CustomerName = data.CustomerName,
                ContactName = data.ContactName,
                Province = data.Province,
                Address = data.Address,
                Phone = data.Phone,
                Email = data.Email,
                IsLocked = data.IsLocked
            };
            return PartnerDataService.UpdateCustomerAsync(p).GetAwaiter().GetResult();
        }

        public static bool DeleteCustomer(int id)
        {
            return PartnerDataService.DeleteCustomerAsync(id).GetAwaiter().GetResult();
        }

        // =====================================================================
        // CÁC DỊCH VỤ CHUNG KHÁC (TỈNH THÀNH)
        // =====================================================================

        public static List<string> ListOfProvinces()
        {
            var list = DictionaryDataService.ListProvincesAsync().GetAwaiter().GetResult();
            return list.Select(p => p.ProvinceName).ToList();
        }
    }
}
