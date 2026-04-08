using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.Models.Security;

namespace SV22T1020442.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu liên quan đến tài khoản
    /// của nhân viên trong hệ thống.
    /// Tài khoản nhân viên được lưu trong bảng Employees.
    /// </summary>
    public class EmployeeAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo EmployeeAccountRepository
        /// </summary>
        /// <param name="connectionString">
        /// Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        /// </param>
        public EmployeeAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Kiểm tra thông tin đăng nhập của nhân viên
        /// </summary>
        /// <param name="userName">Tên đăng nhập (email)</param>
        /// <param name="password">Mật khẩu</param>
        /// <returns>
        /// Trả về thông tin tài khoản nếu hợp lệ, ngược lại trả về null
        /// </returns>
        public async Task<UserAccount?> AuthorizeAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT 
                                EmployeeID AS UserId,
                                Email AS UserName,
                                FullName AS DisplayName,
                                Email,
                                Photo,
                                RoleNames
                           FROM Employees
                           WHERE Email = @userName
                           AND Password = @password
                           AND IsWorking = 1";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new
            {
                userName,
                password
            });
        }

        /// <summary>
        /// Thay đổi mật khẩu của tài khoản nhân viên
        /// </summary>
        /// <param name="userName">Tên đăng nhập (email)</param>
        /// <param name="password">Mật khẩu mới</param>
        /// <returns>true nếu đổi mật khẩu thành công</returns>
        public async Task<bool> ChangePasswordAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Employees
                           SET Password = @password
                           WHERE Email = @userName";

            return await connection.ExecuteAsync(sql, new
            {
                userName,
                password
            }) > 0;
        }
    }
}