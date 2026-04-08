using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.Models.DataDictionary;

namespace SV22T1020442.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện truy xuất dữ liệu bảng Provinces trong cơ sở dữ liệu SQL Server.
    /// Dữ liệu tỉnh/thành được xem như dữ liệu từ điển (Data Dictionary),
    /// chỉ cần cung cấp chức năng lấy toàn bộ danh sách.
    /// </summary>
    public class ProvinceRepository : IDataDictionaryRepository<Province>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo đối tượng ProvinceRepository
        /// </summary>
        /// <param name="connectionString">
        /// Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        /// </param>
        public ProvinceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách tỉnh/thành từ cơ sở dữ liệu
        /// </summary>
        /// <returns>
        /// Danh sách các tỉnh/thành
        /// </returns>
        public async Task<List<Province>> ListAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT ProvinceName
                           FROM Provinces
                           ORDER BY ProvinceName";

            var data = await connection.QueryAsync<Province>(sql);

            return data.ToList();
        }
    }
}