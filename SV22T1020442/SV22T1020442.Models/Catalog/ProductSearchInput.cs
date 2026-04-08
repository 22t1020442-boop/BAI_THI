using SV22T1020442.Models.Common;

namespace SV22T1020442.Models.Catalog
{
    /// <summary>
    /// Tham số dùng để tìm kiếm mặt hàng
    /// </summary>
    public class ProductSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Mã loại hàng cần tìm (0 nếu tìm mọi loại hàng)
        /// </summary>
        public int CategoryID { get; set; } = 0;

        /// <summary>
        /// Mã nhà cung cấp cần tìm (0 nếu tìm mọi nhà cung cấp) - Của Admin
        /// </summary>
        public int SupplierID { get; set; } = 0;

        /// <summary>
        /// Mức giá thấp nhất (Yêu cầu 4) - Của Shop
        /// </summary>
        public decimal MinPrice { get; set; } = 0;

        /// <summary>
        /// Mức giá cao nhất (Yêu cầu 4) - Của Shop
        /// </summary>
        public decimal MaxPrice { get; set; } = 0;
    }
}