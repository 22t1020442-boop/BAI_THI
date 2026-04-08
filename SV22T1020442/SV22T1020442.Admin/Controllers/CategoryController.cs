using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020442.Admin;
using SV22T1020442.BusinessLayers;
using SV22T1020442.Models.Catalog;
using SV22T1020442.Models.Common;
using SV22T1020442.Models.Partner;
using System.Threading.Tasks;

namespace SV22T1020442.Admin.Controllers
{
    /// <summary>
    /// Quản lý loại hàng
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.Employee}")]
    public class CategoryController : Controller
    {
        private const int PAGESIZE = 10; // Hard Code
        /// <summary>
        /// Tên biến dùng để lưu điều kiện tìm kiếm loại hàng trong Session
        /// </summary>
        private const string CATEGORY_SEARCH = "CategorySearchInput";
        /// <summary>
        /// Hiển thị danh sách loại hàng
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>("CATEGORY_SEARCH");
            if (input == null)
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = ""
                };
            return View(input);
        }

        /// <summary>
        /// Tìm kiếm và trả về kết quả
        /// </summary>
        /// <returns></returns>

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await CatalogDataService.ListCategoriesAsync(input);
            ApplicationContext.SetSessionData("CATEGORY_SEARCH", input);
            return View(result);
        }

        /// <summary>
        /// Trang bổ sung loại hàng
        /// </summary>
        /// 
        [Authorize(Roles = WebUserRoles.Administrator)]
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung loại hàng";
            var model = new Category()
            {
                CategoryID = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Trang cập nhật loại hàng
        /// </summary>
        /// 
        [Authorize(Roles = WebUserRoles.Administrator)]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin loại hàng";
            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        /// <summary>
        /// Lưu dữ liệu (Thêm mới hoặc Cập nhật)
        /// </summary>
        /// 
        [Authorize(Roles = WebUserRoles.Administrator)]
        public async Task<IActionResult> SaveData(Category data)
        {
            try
            {
                ViewBag.Title = data.CategoryID == 0 ? "Bổ sung loại hàng" : "Cập nhật thông tin loại hàng";

                // KIỂM TRA TÍNH ĐÚNG CỦA DỮ LIỆU
                if (string.IsNullOrWhiteSpace(data.CategoryName))
                    ModelState.AddModelError(nameof(data.CategoryName), "Vui lòng nhập tên loại hàng");

                if (string.IsNullOrWhiteSpace(data.Description))
                    ModelState.AddModelError(nameof(data.Description), "Vui lòng nhập mô tả loại hàng"); // Đã sửa đúng thuộc tính

                // Nếu dữ liệu không hợp lệ thì trả lại (cho View) để nhập lại
                if (!ModelState.IsValid)
                    return View("Edit", data);

                // LƯU DỮ LIỆU VÀO CSDL
                if (data.CategoryID == 0)
                    await CatalogDataService.AddCategoryAsync(data);
                else
                    await CatalogDataService.UpdateCategoryAsync(data);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Nếu DB có lỗi, nó sẽ nhảy vào đây báo lỗi mà không sập trang
                ModelState.AddModelError("Error", "Hệ thống tạm thời đang bận, vui lòng thử lại sau vài phút.");
                return View("Edit", data);
            }
        }


        /// <summary>
        /// Trang xác nhận xóa loại hàng
        /// </summary>
        /// 
        [Authorize(Roles = WebUserRoles.Administrator)]
        public async Task<IActionResult> Delete(int id)
        {



            // POST: Thực hiện xóa dữ liệu
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteCategoryAsync(id);
                return RedirectToAction("Index");
            }
            //GET: Lẫy dữ liệu cần xóa để hiển thị

            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await CatalogDataService.IsUsedCategoryAsync(id);

            return View(model);
        }

    }
}