using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.Models.Catalog;
using SV22T1020442.Models.Common;

namespace SV22T1020442.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu bảng Categories
    /// trong SQL Server sử dụng thư viện Dapper (bất đồng bộ)
    /// </summary>
    public class CategoryRepository : IGenericRepository<Category>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo repository với chuỗi kết nối cơ sở dữ liệu
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public CategoryRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Đếm số lượng loại hàng theo điều kiện tìm kiếm
        /// </summary>
        /// <param name="searchValue">Giá trị tìm kiếm theo tên loại hàng</param>
        /// <returns>Tổng số loại hàng</returns>
        public async Task<int> CountAsync(string searchValue = "")
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Categories
                           WHERE (@searchValue = '')
                           OR (CategoryName LIKE @search)";

            return await connection.ExecuteScalarAsync<int>(sql, new
            {
                searchValue,
                search = $"%{searchValue}%"
            });
        }

        /// <summary>
        /// Lấy danh sách loại hàng theo phân trang
        /// </summary>
        /// <param name="input">Thông tin phân trang</param>
        /// <returns>Kết quả phân trang loại hàng</returns>
        public async Task<PagedResult<Category>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Category>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = new SqlConnection(_connectionString);

            result.RowCount = await CountAsync(input.SearchValue);

            string sql = @"SELECT *
                           FROM Categories
                           WHERE (@searchValue = '')
                           OR (CategoryName LIKE @search)
                           ORDER BY CategoryName
                           OFFSET @offset ROWS
                           FETCH NEXT @pageSize ROWS ONLY";

            var data = await connection.QueryAsync<Category>(sql, new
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
        /// Lấy thông tin một loại hàng theo mã
        /// </summary>
        /// <param name="categoryID">Mã loại hàng</param>
        /// <returns>Thông tin loại hàng</returns>
        public async Task<Category?> GetAsync(int categoryID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Categories
                           WHERE CategoryID = @categoryID";

            return await connection.QueryFirstOrDefaultAsync<Category>(sql, new
            {
                categoryID
            });
        }

        /// <summary>
        /// Thêm mới loại hàng
        /// </summary>
        /// <param name="data">Thông tin loại hàng</param>
        /// <returns>Mã loại hàng vừa được tạo</returns>
        public async Task<int> AddAsync(Category data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Categories (CategoryName, Description)
                           VALUES (@CategoryName, @Description);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin loại hàng
        /// </summary>
        /// <param name="data">Thông tin loại hàng cần cập nhật</param>
        /// <returns>True nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Category data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Categories
                           SET CategoryName = @CategoryName,
                               Description = @Description
                           WHERE CategoryID = @CategoryID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa loại hàng
        /// </summary>
        /// <param name="categoryID">Mã loại hàng</param>
        /// <returns>True nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int categoryID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Categories
                           WHERE CategoryID = @categoryID";

            int rows = await connection.ExecuteAsync(sql, new { categoryID });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra loại hàng có đang được sử dụng trong bảng Products hay không
        /// </summary>
        /// <param name="categoryID">Mã loại hàng</param>
        /// <returns>True nếu đang được sử dụng</returns>
        public async Task<bool> IsUsedAsync(int categoryID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Products
                           WHERE CategoryID = @categoryID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { categoryID });

            return count > 0;
        }

    }
}