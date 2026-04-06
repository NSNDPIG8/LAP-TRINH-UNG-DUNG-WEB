
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.DataLayers.SQLServer;
using SV22T1020436.Models.Catalog;
using SV22T1020436.Models.Common;

namespace SV22T1020436.BusinessLayers
{
    public static class ProductDataService
    {
        private static readonly IProductRepository productDB;

        static ProductDataService()
        {
            productDB = new ProductRepository(Configuration.ConnectionString);
        }

        public static async Task<PagedResult<Product>> ListProductsAsync(ProductSearchInput input)
        {
            return await productDB.ListAsync(input);
        }

        public static async Task<Product?> GetProductAsync(int productID)
        {
            return await productDB.GetAsync(productID);
        }

        public static async Task<int> AddProductAsync(Product data)
        {
            return await productDB.AddAsync(data);
        }

        public static async Task<bool> UpdateProductAsync(Product data)
        {
            return await productDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteProductAsync(int productID)
        {
            return await productDB.DeleteAsync(productID);
        }

        public static async Task<bool> IsUsedProductAsync(int productID)
        {
            return await productDB.IsUsedAsync(productID);
        }
    }
}
