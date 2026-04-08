using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.Models.Common;
using SV22T1020442.Models.Partner;

namespace SV22T1020442.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện truy xuất dữ liệu bảng Suppliers trong SQL Server
    /// sử dụng thư viện Dapper với các phương thức bất đồng bộ (async)
    /// </summary>
    public class SupplierRepository : IGenericRepository<Supplier>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo repository với chuỗi kết nối đến SQL Server
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối cơ sở dữ liệu</param>
        public SupplierRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Đếm số lượng nhà cung cấp theo điều kiện tìm kiếm
        /// </summary>
        /// <param name="searchValue">Giá trị tìm kiếm</param>
        /// <returns>Tổng số nhà cung cấp</returns>
        public async Task<int> CountAsync(string searchValue = "")
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Suppliers
                           WHERE (@searchValue = '')
                           OR (SupplierName LIKE @search)
                           OR (ContactName LIKE @search)";

            return await connection.ExecuteScalarAsync<int>(sql, new
            {
                searchValue,
                search = $"%{searchValue}%"
            });
        }

        /// <summary>
        /// Lấy danh sách nhà cung cấp theo phân trang
        /// </summary>
        /// <param name="input">Thông tin phân trang</param>
        /// <returns>Kết quả phân trang nhà cung cấp</returns>
        public async Task<PagedResult<Supplier>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Supplier>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = new SqlConnection(_connectionString);

            result.RowCount = await CountAsync(input.SearchValue);

            string sql = @"SELECT *
                           FROM Suppliers
                           WHERE (@searchValue = '')
                           OR (SupplierName LIKE @search)
                           OR (ContactName LIKE @search)
                           ORDER BY SupplierName
                           OFFSET @offset ROWS
                           FETCH NEXT @pageSize ROWS ONLY";

            var data = await connection.QueryAsync<Supplier>(sql, new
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
        /// Lấy thông tin một nhà cung cấp theo mã
        /// </summary>
        /// <param name="supplierID">Mã nhà cung cấp</param>
        /// <returns>Thông tin nhà cung cấp</returns>
        public async Task<Supplier?> GetAsync(int supplierID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Suppliers
                           WHERE SupplierID = @supplierID";

            return await connection.QueryFirstOrDefaultAsync<Supplier>(sql, new
            {
                supplierID
            });
        }

        /// <summary>
        /// Thêm mới nhà cung cấp
        /// </summary>
        /// <param name="data">Thông tin nhà cung cấp</param>
        /// <returns>Mã nhà cung cấp vừa tạo</returns>
        public async Task<int> AddAsync(Supplier data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Suppliers
                           (SupplierName, ContactName, Province, Address, Phone, Email)
                           VALUES
                           (@SupplierName, @ContactName, @Province, @Address, @Phone, @Email);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin nhà cung cấp
        /// </summary>
        /// <param name="data">Thông tin nhà cung cấp cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Supplier data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Suppliers
                           SET SupplierName = @SupplierName,
                               ContactName = @ContactName,
                               Province = @Province,
                               Address = @Address,
                               Phone = @Phone,
                               Email = @Email
                           WHERE SupplierID = @SupplierID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa nhà cung cấp
        /// </summary>
        /// <param name="supplierID">Mã nhà cung cấp</param>
        /// <returns>True nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int supplierID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Suppliers
                           WHERE SupplierID = @supplierID";

            int rows = await connection.ExecuteAsync(sql, new { supplierID });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra nhà cung cấp có đang được sử dụng hay không
        /// </summary>
        /// <param name="supplierID">Mã nhà cung cấp</param>
        /// <returns>True nếu đang được sử dụng</returns>
        public async Task<bool> IsUsedAsync(int supplierID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Products
                           WHERE SupplierID = @supplierID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { supplierID });
            return count > 0;
        }
    }
}