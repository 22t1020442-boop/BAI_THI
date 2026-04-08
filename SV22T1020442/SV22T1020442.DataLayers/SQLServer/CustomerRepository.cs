using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.Models.Common;
using SV22T1020442.Models.Partner;

namespace SV22T1020442.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu bảng Customers
    /// trong SQL Server sử dụng thư viện Dapper (bất đồng bộ)
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo repository với chuỗi kết nối cơ sở dữ liệu
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Đếm số lượng khách hàng theo điều kiện tìm kiếm
        /// </summary>
        public async Task<int> CountAsync(string searchValue = "")
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Customers
                           WHERE (@searchValue = '')
                           OR (CustomerName LIKE @search)
                           OR (ContactName LIKE @search)
                           OR (Phone LIKE @search)";

            return await connection.ExecuteScalarAsync<int>(sql, new
            {
                searchValue,
                search = $"%{searchValue}%"
            });
        }

        /// <summary>
        /// Lấy danh sách khách hàng theo phân trang
        /// </summary>
        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Customer>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = new SqlConnection(_connectionString);

            result.RowCount = await CountAsync(input.SearchValue);

            string sql = @"SELECT CustomerID, CustomerName, ContactName, Province,
                                  Address, Phone, Email, IsLocked
                           FROM Customers
                           WHERE (@searchValue = '')
                           OR (CustomerName LIKE @search)
                           OR (ContactName LIKE @search)
                           OR (Phone LIKE @search)
                           ORDER BY CustomerName
                           OFFSET @offset ROWS
                           FETCH NEXT @pageSize ROWS ONLY";

            var data = await connection.QueryAsync<Customer>(sql, new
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
        /// Lấy thông tin khách hàng theo mã
        /// </summary>
        public async Task<Customer?> GetAsync(int customerID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT CustomerID, CustomerName, ContactName, Province,
                                  Address, Phone, Email, IsLocked
                           FROM Customers
                           WHERE CustomerID = @customerID";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new
            {
                customerID
            });
        }

        /// <summary>
        /// Thêm mới khách hàng
        /// </summary>
        public async Task<int> AddAsync(Customer data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Customers
                           (CustomerName, ContactName, Province, Address, Phone, Email, IsLocked)
                           VALUES
                           (@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, @IsLocked);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        public async Task<bool> UpdateAsync(Customer data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Customers
                           SET CustomerName = @CustomerName,
                               ContactName = @ContactName,
                               Province = @Province,
                               Address = @Address,
                               Phone = @Phone,
                               Email = @Email,
                               IsLocked = @IsLocked
                           WHERE CustomerID = @CustomerID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int customerID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Customers
                           WHERE CustomerID = @customerID";

            int rows = await connection.ExecuteAsync(sql, new { customerID });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra khách hàng có đang được sử dụng trong đơn hàng hay không
        /// </summary>
        public async Task<bool> IsUsedAsync(int customerID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Orders
                           WHERE CustomerID = @customerID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { customerID });

            return count > 0;
        }

        /// <summary>
        /// Kiểm tra email có hợp lệ (không trùng) hay không
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <param name="id">
        /// Nếu id = 0: kiểm tra email khách hàng mới  
        /// Nếu id <> 0: kiểm tra email khi cập nhật khách hàng
        /// </param>
        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql;
            if (id == 0)
            {
                sql = @"SELECT COUNT(*)
                        FROM Customers
                        WHERE Email = @email";
            }
            else
            {
                sql = @"SELECT COUNT(*)
                        FROM Customers
                        WHERE Email = @email
                        AND CustomerID <> @id";
            }
            int count = await connection.ExecuteScalarAsync<int>(sql, new { email, id });
            return count == 0;
        }
    }
}