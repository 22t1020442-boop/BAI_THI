using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020442.BusinessLayers;
using SV22T1020442.Models;
using SV22T1020442.Models.Sales;
using SV22T1020442.Shop.AppCodes;
using SV22T1020442.Shop.Models;

namespace SV22T1020442.Shop.Controllers
{
    [Authorize] 
    public class OrderController : Controller
    {
        [HttpPost]
        public async Task<IActionResult> Checkout(string deliveryProvince, string deliveryAddress)
        {
            // 1. Lấy giỏ hàng từ Cookie ra
            var cart = CookieHelper.Get<List<CartItem>>(Request, "ThaoneCart");
            if (cart == null || cart.Count == 0) return RedirectToAction("Index", "Cart");

            // 2. Lấy CustomerID của khách đang đăng nhập
            var userData = User.GetUserData();
            int customerId = int.Parse(userData.UserId);

            // 3. GỌI SALESDATASERVICE: Tạo đơn hàng mới trước (Bước 1)
            int orderID = await SalesDataService.AddOrderAsync(customerId, deliveryProvince, deliveryAddress);

            if (orderID > 0)
            {
                // 4. GỌI SALESDATASERVICE: Thêm chi tiết từng món hàng vào đơn (Bước 2)
                foreach (var item in cart)
                {
                    var detail = new OrderDetail()
                    {
                        OrderID = orderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    };
                    await SalesDataService.AddDetailAsync(detail);
                }

                // 5. Lưu thành công cả đơn và chi tiết thì xóa giỏ hàng
                CookieHelper.Remove(Response, "ThaoneCart");

                // 6. Chuyển hướng sang trang lịch sử để khách coi lại đơn
                return RedirectToAction("History");
            }

            // Nếu tạo đơn chính thất bại
            ModelState.AddModelError("", "Rất tiếc, đặt hàng thất bại do lỗi hệ thống. Vui lòng thử lại!");
            return RedirectToAction("Index", "Cart");
        }

        public async Task<IActionResult> History()
        {
            var userData = User.GetUserData();
            int currentCustomerId = int.Parse(userData.UserId);

            var condition = new OrderSearchInput()
            {
                Page = 1,
                PageSize = 1000,
                SearchValue = ""
            };

            var result = await SV22T1020442.BusinessLayers.SalesDataService.ListOrdersAsync(condition);

            if (result != null && result.DataItems != null)
            {
                result.DataItems = result.DataItems
                                         .Where(o => o.CustomerID == currentCustomerId)
                                         .OrderByDescending(o => o.OrderTime)
                                         .ToList();
            }

            return View(result);
        }

        public async Task<IActionResult> Details(int id = 0)
        {
            if (id <= 0) return RedirectToAction("History");
            var order = await SV22T1020442.BusinessLayers.SalesDataService.GetOrderAsync(id);
            if (order == null) return RedirectToAction("History");

            ViewBag.Details = await SV22T1020442.BusinessLayers.SalesDataService.ListDetailsAsync(id);

            return View(order);
        }

        public async Task<IActionResult> Cancel(int id = 0)
        {
            if (id <= 0) return RedirectToAction("History");

            bool result = await SV22T1020442.BusinessLayers.SalesDataService.CancelOrderAsync(id);

            if (!result)
            {
                TempData["Message"] = "Không thể hủy đơn hàng này do sai trạng thái!";
            }

            return RedirectToAction("Details", new { id = id });
        }
    }
}