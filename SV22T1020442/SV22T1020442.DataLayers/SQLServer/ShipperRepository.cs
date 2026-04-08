using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.Models.Common;
using SV22T1020442.Models.Partner;

namespace SV22T1020442.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu bảng Shippers
    /// trong SQL Server sử dụng thư viện Dapper (bất đồng bộ)
    /// </summary>
    public class ShipperRepository : IGenericRepository<Shipper>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo repository với chuỗi kết nối cơ sở dữ liệu
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public ShipperRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Đếm số lượng người giao hàng theo điều kiện tìm kiếm
        /// </summary>
        /// <param name="searchValue">Giá trị tìm kiếm theo tên</param>
        /// <returns>Tổng số người giao hàng</returns>
        public async Task<int> CountAsync(string searchValue = "")
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Shippers
                           WHERE (@searchValue = '')
                           OR (ShipperName LIKE @search)";

            return await connection.ExecuteScalarAsync<int>(sql, new
            {
                searchValue,
                search = $"%{searchValue}%"
            });
        }

        /// <summary>
        /// Lấy danh sách người giao hàng theo phân trang
        /// </summary>
        /// <param name="input">Thông tin phân trang</param>
        /// <returns>Kết quả phân trang</returns>
        public async Task<PagedResult<Shipper>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Shipper>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = new SqlConnection(_connectionString);

            result.RowCount = await CountAsync(input.SearchValue);

            string sql = @"SELECT *
                           FROM Shippers
                           WHERE (@searchValue = '')
                           OR (ShipperName LIKE @search)
                           ORDER BY ShipperName
                           OFFSET @offset ROWS
                           FETCH NEXT @pageSize ROWS ONLY";

            var data = await connection.QueryAsync<Shipper>(sql, new
            {
                searchValue = input.SearchValue,
                search = $"%{input.SearchValue}%",
                offset = input.Offset,
                pageSize = input.PageSize
            });

            result.DataItems = data.ToList();
            return result;
        }

        /// <summary>
        /// Lấy thông tin người giao hàng theo mã
        /// </summary>
        /// <param name="shipperID">Mã người giao hàng</param>
        /// <returns>Thông tin người giao hàng</returns>
        public async Task<Shipper?> GetAsync(int shipperID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Shippers
                           WHERE ShipperID = @shipperID";

            return await connection.QueryFirstOrDefaultAsync<Shipper>(sql, new
            {
                shipperID
            });
        }

        /// <summary>
        /// Thêm mới người giao hàng
        /// </summary>
        /// <param name="data">Thông tin người giao hàng</param>
        /// <returns>Mã người giao hàng vừa được tạo</returns>
        public async Task<int> AddAsync(Shipper data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Shippers (ShipperName, Phone)
                           VALUES (@ShipperName, @Phone);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin người giao hàng
        /// </summary>
        /// <param name="data">Thông tin người giao hàng cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Shipper data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Shippers
                           SET ShipperName = @ShipperName,
                               Phone = @Phone
                           WHERE ShipperID = @ShipperID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa người giao hàng
        /// </summary>
        /// <param name="shipperID">Mã người giao hàng</param>
        /// <returns>True nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int shipperID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Shippers
                           WHERE ShipperID = @shipperID";

            int rows = await connection.ExecuteAsync(sql, new { shipperID });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra người giao hàng có đang được sử dụng trong đơn hàng hay không
        /// </summary>
        /// <param name="shipperID">Mã người giao hàng</param>
        /// <returns>True nếu đang được sử dụng</returns>
        public async Task<bool> IsUsedAsync(int shipperID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Orders
                           WHERE ShipperID = @shipperID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { shipperID });

            return count > 0;
        }
    }
}