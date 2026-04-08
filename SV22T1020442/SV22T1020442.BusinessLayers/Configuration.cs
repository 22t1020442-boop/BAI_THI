
namespace SV22T1020442.BusinessLayers
{
    /// <summary>
    /// Lớp lưu giữ các thông tin cấu hình cho BussinessLayer
    /// </summary>
    public static class Configuration
    {
        private static string _connectionString = "Server=10.211.55.2;Database=LiteCommerceDB;User Id=sa;Password=SqlPass12345!;TrustServerCertificate=True;";
        /// <summary>
        /// Khởi tạo các cấu hình cho BussinessLayer
        /// (Hàm này phải gọi trước khi chạy ứng dụng)
        /// </summary>
        /// <param name="connectionString"></param>
        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>
        /// Thuộc tính trả về chuỗi tham số kết nối đến CSDL của hệ thống
        /// </summary>
        public static string ConnectionString => _connectionString;

    }
}
