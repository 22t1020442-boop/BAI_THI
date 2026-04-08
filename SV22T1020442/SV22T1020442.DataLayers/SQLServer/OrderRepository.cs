using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020442.DataLayers.Interfaces;
using SV22T1020442.Models.Common;
using SV22T1020442.Models.Sales;

namespace SV22T1020442.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu cho bảng Orders và OrderDetails
    /// </summary>
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Khởi tạo OrderRepository
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối CSDL</param>
        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Tìm kiếm và lấy danh sách đơn hàng có phân trang
        /// </summary>
        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var result = new PagedResult<OrderViewInfo>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            string countSql = @"SELECT COUNT(*)
                                FROM Orders o
                                LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                                WHERE (@status = 0 OR o.Status = @status)
                                AND (@dateFrom IS NULL OR o.OrderTime >= @dateFrom)
                                AND (@dateTo IS NULL OR o.OrderTime <= @dateTo)
                                AND (@searchValue = '' OR c.CustomerName LIKE '%' + @searchValue + '%')";

            result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, new
            {
                status = (int)input.Status,
                dateFrom = input.DateFrom,
                dateTo = input.DateTo,
                searchValue = input.SearchValue ?? ""
            });

            string sql = @"SELECT o.*, 
                                  c.CustomerName, c.ContactName CustomerContactName,
                                  c.Email CustomerEmail, c.Phone CustomerPhone, c.Address CustomerAddress,
                                  e.FullName EmployeeName,
                                  s.ShipperName, s.Phone ShipperPhone
                           FROM Orders o
                           LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                           LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                           LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                           WHERE (@status = 0 OR o.Status = @status)
                           AND (@dateFrom IS NULL OR o.OrderTime >= @dateFrom)
                           AND (@dateTo IS NULL OR o.OrderTime <= @dateTo)
                           AND (@searchValue = '' OR c.CustomerName LIKE '%' + @searchValue + '%')
                           ORDER BY o.OrderTime DESC
                           OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            result.DataItems = (await connection.QueryAsync<OrderViewInfo>(sql, new
            {
                status = (int)input.Status,
                dateFrom = input.DateFrom,
                dateTo = input.DateTo,
                offset = input.Offset,
                pageSize = input.PageSize,
                searchValue = input.SearchValue ?? "",
            })).ToList();

            return result;
        }

        /// <summary>
        /// Lấy thông tin 1 đơn hàng
        /// </summary>
        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT o.*, 
                                  c.CustomerName, c.ContactName CustomerContactName,
                                  c.Email CustomerEmail, c.Phone CustomerPhone, c.Address CustomerAddress,
                                  e.FullName EmployeeName,
                                  s.ShipperName, s.Phone ShipperPhone
                           FROM Orders o
                           LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                           LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                           LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                           WHERE o.OrderID = @orderID";

            return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new { orderID });
        }

        /// <summary>
        /// Thêm đơn hàng
        /// </summary>
        public async Task<int> AddAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Orders
                           (CustomerID, OrderTime, DeliveryProvince, DeliveryAddress,
                            EmployeeID, AcceptTime, ShipperID, ShippedTime, FinishedTime, Status)
                           VALUES
                           (@CustomerID, @OrderTime, @DeliveryProvince, @DeliveryAddress,
                            @EmployeeID, @AcceptTime, @ShipperID, @ShippedTime, @FinishedTime, @Status);
                           SELECT CAST(SCOPE_IDENTITY() as int);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật đơn hàng
        /// </summary>
        /// 
        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"UPDATE Orders
                   SET CustomerID = @CustomerID,
                       DeliveryProvince = @DeliveryProvince,
                       DeliveryAddress = @DeliveryAddress,
                       EmployeeID = @EmployeeID,
                       AcceptTime = @AcceptTime,
                       ShipperID = @ShipperID,
                       ShippedTime = @ShippedTime,
                       FinishedTime = @FinishedTime,
                       Status = @Status
                   WHERE OrderID = @OrderID";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> UpdateStatusAsync(int orderID, int status, int? employeeID, DateTime? acceptTime)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Orders 
                   SET Status = @status, 
                       EmployeeID = ISNULL(@employeeID, EmployeeID), 
                       AcceptTime = ISNULL(@acceptTime, AcceptTime)
                   WHERE OrderID = @orderID";

            return await connection.ExecuteAsync(sql, new { orderID, status, employeeID, acceptTime }) > 0;
        }

        /// <summary>
        /// Xóa đơn hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Orders WHERE OrderID = @orderID";

            return await connection.ExecuteAsync(sql, new { orderID }) > 0;
        }

        /// <summary>
        /// Lấy danh sách mặt hàng trong đơn hàng
        /// </summary>
        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT od.*, p.ProductName, p.Photo
                           FROM OrderDetails od
                           JOIN Products p ON od.ProductID = p.ProductID
                           WHERE od.OrderID = @orderID";

            return (await connection.QueryAsync<OrderDetailViewInfo>(sql, new { orderID })).ToList();
        }

        /// <summary>
        /// Lấy chi tiết 1 mặt hàng trong đơn hàng
        /// </summary>
        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT od.*, p.ProductName, p.Photo
                           FROM OrderDetails od
                           JOIN Products p ON od.ProductID = p.ProductID
                           WHERE od.OrderID = @orderID AND od.ProductID = @productID";

            return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(sql,
                new { orderID, productID });
        }

        /// <summary>
        /// Thêm mặt hàng vào đơn hàng
        /// </summary>
        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO OrderDetails
                           (OrderID, ProductID, Quantity, SalePrice)
                           VALUES
                           (@OrderID, @ProductID, @Quantity, @SalePrice)";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        /// <summary>
        /// Cập nhật mặt hàng trong đơn hàng
        /// </summary>
        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE OrderDetails
                           SET Quantity = @Quantity,
                               SalePrice = @SalePrice
                           WHERE OrderID = @OrderID
                           AND ProductID = @ProductID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        /// <summary>
        /// Xóa mặt hàng khỏi đơn hàng
        /// </summary>
        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM OrderDetails
                           WHERE OrderID = @orderID
                           AND ProductID = @productID";

            return await connection.ExecuteAsync(sql, new { orderID, productID }) > 0;
        }
    }
}