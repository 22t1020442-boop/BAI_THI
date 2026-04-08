using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020442.Admin;
using SV22T1020442.Models.Common;
using SV22T1020442.Models.Partner;
using System.Threading.Tasks;

namespace SV22T1020336.Admin.Controllers
{
    /// <summary>
    /// Quản lý người giao hàng
    /// </summary>
    /// 
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.Employee}")]
    public class ShipperController : Controller
    {
        private const int PAGESIZE = 10; // Hard Code
        /// <summary>
        /// Tên biến dùng để lưu điều kiện tìm kiếm khách hàng trong Session
        /// </summary>
        private const string SHIPPER_SEARCH = "ShipperSearchInput";

        /// <summary>
        /// Nhập đầu vào tìm kiếm -> Hiển thị kết quả
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>("SHIPPER_SEARCH");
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
            var result = await PartnerDataService.ListShippersAsync(input);
            ApplicationContext.SetSessionData("SHIPPER_SEARCH", input);
            return View(result);
        }

        /// <summary>
        /// Thêm mới người giao hàng
        /// </summary>
        /// 
        [Authorize(Roles = WebUserRoles.Administrator)]
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung người giao hàng";
            var model = new Shipper()
            {
                ShipperID = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Cập nhật thông tin người giao hàng
        /// </summary>
        /// 
        [Authorize(Roles = WebUserRoles.Administrator)]
        public async Task<IActionResult> Edit(int id)
        {

            ViewBag.Title = "Cập nhật thông tin người giao hàng";
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");


            return View(model);
        }

        [Authorize(Roles = WebUserRoles.Administrator)]
        [HttpPost]
        public async Task<IActionResult> SaveData(Shipper data)  // Binding du lieu
        {
            try
            {
                ViewBag.Title = data.ShipperID == 0 ? "Bổ sung người giao hàng" : "Cập nhật thông tin người giao hàng";

                if (string.IsNullOrWhiteSpace(data.ShipperName))
                    ModelState.AddModelError(nameof(data.ShipperName), "Vui lòng nhập tên người giao hàng");

                if (string.IsNullOrWhiteSpace(data.Phone))
                    ModelState.AddModelError(nameof(data.Phone), "Số điện thoại không được để trống");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                if (data.ShipperID == 0)
                    await PartnerDataService.AddShipperAsync(data);
                else
                    await PartnerDataService.UpdateShipperAsync(data);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                //Ghi log lỗi với các thông tin nằm trong exception
                //ex.Message
                //ex.StackTrace
                ModelState.AddModelError("Error", "Hệ thống tạm thời đang bận, vui lòng thử lại sau vài phút ");
                return View("Edit", data);

            }

            ViewBag.Title = data.ShipperID == 0 ? " Bổ sung người giao hàng" : " Cập nhật thông tin người giao hàng";

            //KIỂM TRA TÍNH ĐÚNG CỦA DỮ LIỆU

            //Sử dụng ModelState để lưu thông tin lỗi và chuyển thông báo lỗi ra View
            // Giả thiết: Yêu cầu phải nhập tên, email,tỉnh thành

            if (string.IsNullOrWhiteSpace(data.ShipperName))
                ModelState.AddModelError(nameof(data.ShipperName), "Vui lòng nhập tên người giao hàng");

            if (string.IsNullOrWhiteSpace(data.Phone))
                ModelState.AddModelError(nameof(data.Phone), "Số điện thoại không được để trống");

            //Nếu dữ liệu không hợp lệ thì trả lại (cho View) để nhập lại
            if (!ModelState.IsValid)
                return View("Edit", data);




            // LƯU DỮ LIỆU VÀO CSDL
            if (data.ShipperID == 0)
                await PartnerDataService.AddShipperAsync(data);
            else
                await PartnerDataService.UpdateShipperAsync(data);
            return RedirectToAction("Index");
        }


        /// <summary>
        /// Xóa người giao hàng
        /// </summary>
        /// 
        [Authorize(Roles = WebUserRoles.Administrator)]
        public async Task<IActionResult> Delete(int id)
        {

            // POST: Thực hiện xóa dữ liệu
            if (Request.Method == "POST")
            {
                await PartnerDataService.DeleteShipperAsync(id);
                return RedirectToAction("Index");
            }
            //GET: Lẫy dữ liệu cần xóa để hiển thị

            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await PartnerDataService.IsUsedShipperAsync(id);

            return View(model);
        }
    }
}