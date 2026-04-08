using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.Models.Common;
using SV22T1020442.Models.HR;

namespace SV22T1020442.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu bảng Employees trong SQL Server.
    /// Lớp này cài đặt interface IEmployeeRepository và sử dụng thư viện Dapper
    /// để thao tác với cơ sở dữ liệu.
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo đối tượng EmployeeRepository
        /// </summary>
        /// <param name="connectionString">
        /// Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        /// </param>
        public EmployeeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Lấy danh sách nhân viên theo điều kiện tìm kiếm và phân trang
        /// </summary>
        /// <param name="input">Thông tin tìm kiếm và phân trang</param>
        /// <returns>Kết quả dữ liệu phân trang</returns>
        public async Task<PagedResult<Employee>> ListAsync(PaginationSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var result = new PagedResult<Employee>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            string countSql = @"SELECT COUNT(*)
                                FROM Employees
                                WHERE (@searchValue = ''
                                OR FullName LIKE '%' + @searchValue + '%'
                                OR Email LIKE '%' + @searchValue + '%')";

            result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, new
            {
                searchValue = input.SearchValue
            });

            string dataSql = @"SELECT EmployeeID, FullName, BirthDate, Address,
                                      Phone, Email, Photo, IsWorking
                               FROM Employees
                               WHERE (@searchValue = ''
                               OR FullName LIKE '%' + @searchValue + '%'
                               OR Email LIKE '%' + @searchValue + '%')
                               ORDER BY FullName
                               OFFSET @offset ROWS
                               FETCH NEXT @pageSize ROWS ONLY";

            result.DataItems = (await connection.QueryAsync<Employee>(dataSql, new
            {
                searchValue = input.SearchValue,
                offset = input.Offset,
                pageSize = input.PageSize
            })).ToList();

            return result;
        }

        /// <summary>
        /// Lấy thông tin của một nhân viên theo mã
        /// </summary>
        /// <param name="id">Mã nhân viên</param>
        /// <returns>Thông tin nhân viên nếu tồn tại, ngược lại trả về null</returns>
        public async Task<Employee?> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT EmployeeID, FullName, BirthDate, Address,
                                  Phone, Email, Photo, IsWorking
                           FROM Employees
                           WHERE EmployeeID = @id";

            return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { id });
        }

        /// <summary>
        /// Thêm một nhân viên mới vào cơ sở dữ liệu
        /// </summary>
        /// <param name="data">Thông tin nhân viên cần thêm</param>
        /// <returns>Mã nhân viên vừa được tạo</returns>
        public async Task<int> AddAsync(Employee data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Employees
                           (FullName, BirthDate, Address, Phone, Email, Photo, IsWorking)
                           VALUES
                           (@FullName, @BirthDate, @Address, @Phone, @Email, @Photo, @IsWorking);
                           SELECT CAST(SCOPE_IDENTITY() as int);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật thông tin nhân viên
        /// </summary>
        /// <param name="data">Dữ liệu nhân viên cần cập nhật</param>
        /// <returns>true nếu cập nhật thành công</returns>
        public async Task<bool> UpdateAsync(Employee data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Employees
                           SET FullName = @FullName,
                               BirthDate = @BirthDate,
                               Address = @Address,
                               Phone = @Phone,
                               Email = @Email,
                               Photo = @Photo,
                               IsWorking = @IsWorking
                           WHERE EmployeeID = @EmployeeID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        /// <summary>
        /// Xóa nhân viên khỏi cơ sở dữ liệu
        /// </summary>
        /// <param name="id">Mã nhân viên cần xóa</param>
        /// <returns>true nếu xóa thành công</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Employees
                           WHERE EmployeeID = @id";

            return await connection.ExecuteAsync(sql, new { id }) > 0;
        }

        /// <summary>
        /// Kiểm tra xem nhân viên có dữ liệu liên quan hay không
        /// (ví dụ: đã lập đơn hàng)
        /// </summary>
        /// <param name="id">Mã nhân viên</param>
        /// <returns>true nếu có dữ liệu liên quan</returns>
        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Orders
                           WHERE EmployeeID = @id";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { id });

            return count > 0;
        }

        /// <summary>
        /// Kiểm tra email của nhân viên có hợp lệ hay không
        /// (email không được trùng với nhân viên khác)
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <param name="id">
        /// Nếu id = 0: kiểm tra email của nhân viên mới
        /// Nếu id <> 0: kiểm tra email của nhân viên đang chỉnh sửa
        /// </param>
        /// <returns>true nếu email hợp lệ</returns>
        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql;

            if (id == 0)
            {
                sql = @"SELECT COUNT(*)
                        FROM Employees
                        WHERE Email = @email";
            }
            else
            {
                sql = @"SELECT COUNT(*)
                        FROM Employees
                        WHERE Email = @email
                        AND EmployeeID <> @id";
            }

            int count = await connection.ExecuteScalarAsync<int>(sql, new { email, id });

            return count == 0;
        }
    }
}