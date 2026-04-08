using SV22T1020442.BusinessLayers;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.DataLayers.SQLServer;
using SV22T1020442.Models.Common;
using SV22T1020442.Models.Partner;
using Microsoft.Data.SqlClient;
using Dapper;

/// <summary>
/// Cung cấp các chức năng xử lý dữ liệu liên quan đến các đối tác của hệ thống
/// bao gồm: nhà cung cấp (Supplier), khách hàng (Customer) và người giao hàng (Shipper)
/// </summary>
public static class PartnerDataService
{
    private static readonly IGenericRepository<Supplier> supplierDB;
    private static readonly ICustomerRepository customerDB;
    private static readonly IGenericRepository<Shipper> shipperDB;

    /// <summary>
    /// Ctor
    /// </summary>
    static PartnerDataService()
    {
        supplierDB = new SupplierRepository(Configuration.ConnectionString);
        customerDB = new CustomerRepository(Configuration.ConnectionString);
        shipperDB = new ShipperRepository(Configuration.ConnectionString);
    }

    #region Supplier

    /// <summary>
    /// Tìm kiếm và lấy danh sách nhà cung cấp dưới dạng phân trang.
    /// </summary>
    /// <param name="input">
    /// Thông tin tìm kiếm và phân trang (từ khóa tìm kiếm, trang cần hiển thị, số dòng mỗi trang).
    /// </param>
    /// <returns>
    /// Kết quả tìm kiếm dưới dạng danh sách nhà cung cấp có phân trang.
    /// </returns>
    public static async Task<PagedResult<Supplier>> ListSuppliersAsync(PaginationSearchInput input)
    {
        return await supplierDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một nhà cung cấp dựa vào mã nhà cung cấp.
    /// </summary>
    /// <param name="supplierID">Mã nhà cung cấp cần tìm.</param>
    /// <returns>
    /// Đối tượng Supplier nếu tìm thấy, ngược lại trả về null.
    /// </returns>
    public static async Task<Supplier?> GetSupplierAsync(int supplierID)
    {
        return await supplierDB.GetAsync(supplierID);
    }

    /// <summary>
    /// Bổ sung một nhà cung cấp mới vào hệ thống.
    /// </summary>
    /// <param name="data">Thông tin nhà cung cấp cần bổ sung.</param>
    /// <returns>Mã nhà cung cấp được tạo mới.</returns>
    public static async Task<int> AddSupplierAsync(Supplier data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await supplierDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một nhà cung cấp.
    /// </summary>
    /// <param name="data">Thông tin nhà cung cấp cần cập nhật.</param>
    /// <returns>
    /// True nếu cập nhật thành công, ngược lại False.
    /// </returns>
    public static async Task<bool> UpdateSupplierAsync(Supplier data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await supplierDB.UpdateAsync(data);
    }

    /// <summary>
    /// Xóa một nhà cung cấp dựa vào mã nhà cung cấp.
    /// </summary>
    /// <param name="supplierID">Mã nhà cung cấp cần xóa.</param>
    /// <returns>
    /// True nếu xóa thành công, False nếu nhà cung cấp đang được sử dụng
    /// hoặc việc xóa không thực hiện được.
    /// </returns>
    public static async Task<bool> DeleteSupplierAsync(int supplierID)
    {
        if (await supplierDB.IsUsedAsync(supplierID))
            return false;

        return await supplierDB.DeleteAsync(supplierID);
    }

    /// <summary>
    /// Kiểm tra xem một nhà cung cấp có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    /// <param name="supplierID">Mã nhà cung cấp cần kiểm tra.</param>
    /// <returns>
    /// True nếu nhà cung cấp đang được sử dụng, ngược lại False.
    /// </returns>
    public static async Task<bool> IsUsedSupplierAsync(int supplierID)
    {
        return await supplierDB.IsUsedAsync(supplierID);
    }

    #endregion

    #region Customer

    /// <summary>
    /// Tìm kiếm và lấy danh sách khách hàng dưới dạng phân trang.
    /// </summary>
    /// <param name="input">
    /// Thông tin tìm kiếm và phân trang.
    /// </param>
    /// <returns>
    /// Danh sách khách hàng phù hợp với điều kiện tìm kiếm.
    /// </returns>
    public static async Task<PagedResult<Customer>> ListCustomersAsync(PaginationSearchInput input)
    {
        return await customerDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một khách hàng dựa vào mã khách hàng.
    /// </summary>
    /// <param name="customerID">Mã khách hàng cần tìm.</param>
    /// <returns>
    /// Đối tượng Customer nếu tìm thấy, ngược lại trả về null.
    /// </returns>
    public static async Task<Customer?> GetCustomerAsync(int customerID)
    {
        return await customerDB.GetAsync(customerID);
    }

    /// <summary>
    /// Bổ sung một khách hàng mới vào hệ thống.
    /// </summary>
    /// <param name="data">Thông tin khách hàng cần bổ sung.</param>
    /// <returns>Mã khách hàng được tạo mới.</returns>
    public static async Task<int> AddCustomerAsync(Customer data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await customerDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một khách hàng.
    /// </summary>
    /// <param name="data">Thông tin khách hàng cần cập nhật.</param>
    /// <returns>
    /// True nếu cập nhật thành công, ngược lại False.
    /// </returns>
    public static async Task<bool> UpdateCustomerProfileAsync(Customer data)
    {
        using var connection = new SqlConnection(Configuration.ConnectionString);
        string sql = @"UPDATE Customers 
                   SET CustomerName = @CustomerName, 
                       Phone = @Phone, 
                       Address = @Address,
                       Province = @Province
                   WHERE Email = @Email";
        return await connection.ExecuteAsync(sql, data) > 0;
    }
    /// <summary>
    /// Xóa một khách hàng dựa vào mã khách hàng.
    /// </summary>
    /// <param name="customerID">Mã khách hàng cần xóa.</param>
    /// <returns>
    /// True nếu xóa thành công, False nếu khách hàng đang được sử dụng
    /// hoặc việc xóa không thực hiện được.
    /// </returns>
    public static async Task<bool> DeleteCustomerAsync(int customerID)
    {
        if (await customerDB.IsUsedAsync(customerID))
            return false;

        return await customerDB.DeleteAsync(customerID);
    }

    /// <summary>
    /// Kiểm tra xem một khách hàng có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    /// <param name="customerID">Mã khách hàng cần kiểm tra.</param>
    /// <returns>
    /// True nếu khách hàng đang được sử dụng, ngược lại False.
    /// </returns>
    public static async Task<bool> IsUsedCustomerAsync(int customerID)
    {
        return await customerDB.IsUsedAsync(customerID);
    }

    /// <summary>
    /// Kiểm tra xem email của khách hàng có hợp lệ không
    /// </summary>
    /// <param name="email">Địa chỉ email cần kiểm tra</param>
    /// <param name="customerID">
    /// Bằng 0 nếu kiểm tra email đối với khách hàng mới.
    /// Khác 0 nếu kiểm tra email của khách hàng có mã là <paramref name="customerID"/>
    /// </param>
    /// <returns></returns>
    public static async Task<bool> ValidateCustomerEmailAsync(string email, int customerID = 0)
    {
        return await customerDB.ValidateEmailAsync(email, customerID);
    }
    public static async Task<bool> SetCustomerPasswordAsync(string email, string password)
    {
        using var connection = new SqlConnection(Configuration.ConnectionString);
        string sql = "UPDATE Customers SET Password = @Password WHERE Email = @Email";
        return await connection.ExecuteAsync(sql, new { Email = email, Password = password }) > 0;
    }

    public static async Task<SV22T1020442.Models.Security.UserAccount?> AuthorizeCustomerAsync(string email, string password)
    {
        using var connection = new SqlConnection(Configuration.ConnectionString);
        // Lưu ý: @Password truyền vào đây đã được HashMD5 ở Controller
        string sql = @"SELECT CAST(CustomerID AS NVARCHAR(50)) as UserId, 
                              Email as UserName, 
                              CustomerName as DisplayName, 
                              '' as Photo, 
                              'customer' as RoleNames 
                       FROM Customers 
                       WHERE Email = @Email AND LOWER(Password) = LOWER(@Password)";
        return await connection.QueryFirstOrDefaultAsync<SV22T1020442.Models.Security.UserAccount>(sql, new { Email = email, Password = password });
    }

    public static async Task<bool> ChangeCustomerPasswordAsync(string email, string oldPassword, string newPassword)
    {
        using var connection = new SqlConnection(Configuration.ConnectionString);
        await connection.OpenAsync();

        // 1. Kiểm tra mật khẩu cũ có khớp không
        string checkSql = "SELECT COUNT(*) FROM Customers WHERE Email = @Email AND Password = @OldPassword";
        int count = await connection.ExecuteScalarAsync<int>(checkSql, new { Email = email, OldPassword = oldPassword });

        if (count == 0) return false; // Sai mật khẩu cũ

        // 2. Cập nhật mật khẩu mới
        string updateSql = "UPDATE Customers SET Password = @NewPassword WHERE Email = @Email";
        return await connection.ExecuteAsync(updateSql, new { Email = email, NewPassword = newPassword }) > 0;
    }

    public static async Task<bool> UpdateCustomerAsync(SV22T1020442.Models.Partner.Customer data)
    {
        using var connection = new Microsoft.Data.SqlClient.SqlConnection(Configuration.ConnectionString);
        await connection.OpenAsync();

        string sql = @"UPDATE Customers 
                   SET CustomerName = @CustomerName, 
                       ContactName = @ContactName,
                       Province = @Province, 
                       Address = @Address, 
                       Phone = @Phone, 
                       Email = @Email,
                       IsLocked = @IsLocked
                   WHERE CustomerID = @CustomerID";

        return await connection.ExecuteAsync(sql, data) > 0;
    }

    #endregion

    #region Shipper

    /// <summary>
    /// Tìm kiếm và lấy danh sách người giao hàng dưới dạng phân trang.
    /// </summary>
    /// <param name="input">
    /// Thông tin tìm kiếm và phân trang.
    /// </param>
    /// <returns>
    /// Danh sách người giao hàng phù hợp với điều kiện tìm kiếm.
    /// </returns>
    public static async Task<PagedResult<Shipper>> ListShippersAsync(PaginationSearchInput input)
    {
        return await shipperDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một người giao hàng dựa vào mã người giao hàng.
    /// </summary>
    /// <param name="shipperID">Mã người giao hàng cần tìm.</param>
    /// <returns>
    /// Đối tượng Shipper nếu tìm thấy, ngược lại trả về null.
    /// </returns>
    public static async Task<Shipper?> GetShipperAsync(int shipperID)
    {
        return await shipperDB.GetAsync(shipperID);
    }

    /// <summary>
    /// Bổ sung một người giao hàng mới vào hệ thống.
    /// </summary>
    /// <param name="data">Thông tin người giao hàng cần bổ sung.</param>
    /// <returns>Mã người giao hàng được tạo mới.</returns>
    public static async Task<int> AddShipperAsync(Shipper data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await shipperDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một người giao hàng.
    /// </summary>
    /// <param name="data">Thông tin người giao hàng cần cập nhật.</param>
    /// <returns>
    /// True nếu cập nhật thành công, ngược lại False.
    /// </returns>
    public static async Task<bool> UpdateShipperAsync(Shipper data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await shipperDB.UpdateAsync(data);
    }

    /// <summary>
    /// Xóa một người giao hàng dựa vào mã người giao hàng.
    /// </summary>
    /// <param name="shipperID">Mã người giao hàng cần xóa.</param>
    /// <returns>
    /// True nếu xóa thành công, False nếu người giao hàng đang được sử dụng
    /// hoặc việc xóa không thực hiện được.
    /// </returns>
    public static async Task<bool> DeleteShipperAsync(int shipperID)
    {
        if (await shipperDB.IsUsedAsync(shipperID))
            return false;

        return await shipperDB.DeleteAsync(shipperID);
    }

    /// <summary>
    /// Kiểm tra xem một người giao hàng có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    /// <param name="shipperID">Mã người giao hàng cần kiểm tra.</param>
    /// <returns>
    /// True nếu người giao hàng đang được sử dụng, ngược lại False.
    /// </returns>
    public static async Task<bool> IsUsedShipperAsync(int shipperID)
    {
        return await shipperDB.IsUsedAsync(shipperID);
    }

    #endregion
}