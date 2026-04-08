using Microsoft.AspNetCore.Mvc;
using SV22T1020442.BusinessLayers;
using SV22T1020442.Models.Catalog;
using SV22T1020442.Models.Common;

namespace SV22T1020442.Shop.Controllers
{
    public class ProductController : Controller
    {
        // 1. HÀM HIỂN THỊ DANH SÁCH & TÌM KIẾM 
        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            input.Page = input.Page > 0 ? input.Page : 1;
            input.PageSize = 12; 
            input.SearchValue = string.IsNullOrWhiteSpace(input.SearchValue) ? "" : input.SearchValue;

            // Lấy danh sách sản phẩm
            var result = await CatalogDataService.ListProductsAsync(input);

            // Lấy danh sách loại hàng để ném ra View 
            var categoryResult = await CatalogDataService.ListCategoriesAsync(new PaginationSearchInput { Page = 1, PageSize = 9999, SearchValue = "" });
            ViewBag.Categories = categoryResult.DataItems;

            return View(result);
        }

        // 2. HÀM HIỂN THỊ CHI TIẾT SẢN PHẨM 
        public async Task<IActionResult> Details(int id)
        {
            // Lấy thông tin mặt hàng theo mã (id)
            var product = await CatalogDataService.GetProductAsync(id);

            // Nếu không tìm thấy hàng thì quay về trang chủ sản phẩm
            if (product == null)
            {
                return RedirectToAction("Index");
            }

            // Lấy thêm ảnh phụ và thuộc tính nếu có
            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);
            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);

            return View(product);
        }
    }
}