using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.DataLayers.SQLServer;
using SV22T1020436.Models.Catalog;
using SV22T1020436.Models.Common;

namespace SV22T1020436.BusinessLayers
{
    public static class CategoryDataService
    {
        private static readonly IGenericRepository<Category> categoryDB;

        static CategoryDataService()
        {
            categoryDB = new CategoryRepository(Configuration.ConnectionString);
        }

        public static Task<PagedResult<Category>> ListCategoriesAsync(PaginationSearchInput input)
            => categoryDB.ListAsync(input);

        public static Task<Category?> GetCategoryAsync(int categoryID)
            => categoryDB.GetAsync(categoryID);

        public static Task<int> AddCategoryAsync(Category data)
            => categoryDB.AddAsync(data);

        public static Task<bool> UpdateCategoryAsync(Category data)
            => categoryDB.UpdateAsync(data);

        public static async Task<bool> DeleteCategoryAsync(int categoryID)
        {
            if (await categoryDB.IsUsedAsync(categoryID))
                return false;
            return await categoryDB.DeleteAsync(categoryID);
        }

        public static Task<bool> IsUsedCategoryAsync(int categoryID)
            => categoryDB.IsUsedAsync(categoryID);
    }
}

