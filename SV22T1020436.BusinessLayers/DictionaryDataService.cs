using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.DataLayers.SQLServer;
using SV22T1020436.Models.DataDictionary;
using System.Threading.Tasks;

namespace SV22T1020436.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến từ điển dữ liệu
    /// </summary>
    public static class DictionaryDataService
    {
        private static IDataDictionaryRepository<Province> provinceDB
            => new ProvinceRepository(Configuration.ConnectionString);

        /// <summary>
        /// Lấy danh sách tỉnh thành
        /// </summary>
        public static async Task<List<Province>> ListProvincesAsync()
        {
            return await provinceDB.ListAsync();
        }
    }
}