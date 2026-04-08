using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020442.BusinessLayers;
using SV22T1020442.Models.Partner;
using SV22T1020442.Shop.AppCodes;

namespace SV22T1020442.Shop.Controllers
{
    public class AccountController : Controller
    {
        #region 1. ĐĂNG NHẬP & ĐĂNG XUẤT

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            string hashedPass = CryptHelper.HashMD5(password);
            var user = await PartnerDataService.AuthorizeCustomerAsync(username, hashedPass);

            if (user != null)
            {
                var userData = new WebUserData
                {
                    UserId = user.UserId,
                    DisplayName = user.DisplayName,
                    Email = username
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    userData.CreatePrincipal());

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("Error", "Sai tên đăng nhập hoặc mật khẩu");
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        #endregion

        #region 2. ĐĂNG KÝ TÀI KHOẢN (Yêu cầu 2)

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(Customer data, string password)
        {
            if (string.IsNullOrWhiteSpace(data.Email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đủ thông tin!");
                return View(data);
            }

            // Kiểm tra email đã tồn tại chưa
            if (!await PartnerDataService.ValidateCustomerEmailAsync(data.Email, 0))
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng!");
                return View(data);
            }

            data.ContactName = data.CustomerName;
            int customerId = await PartnerDataService.AddCustomerAsync(data);

            if (customerId > 0)
            {
                // Lưu mật khẩu đã băm vào cột Password của bảng Customers
                await PartnerDataService.SetCustomerPasswordAsync(data.Email, CryptHelper.HashMD5(password));
            }

            return RedirectToAction("Login");
        }

        #endregion

        #region 3. THÔNG TIN CÁ NHÂN & ĐỔI MẬT KHẨU (Yêu cầu 3)

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userData = User.GetUserData();
            var customer = await PartnerDataService.GetCustomerAsync(int.Parse(userData.UserId));
            return View(customer);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Profile(Customer data)
        {
            var userData = User.GetUserData();
            data.Email = userData.Email; 

            bool result = await PartnerDataService.UpdateCustomerProfileAsync(data);
            if (result) ViewBag.Message = "Cập nhật thông tin thành công!";

            return View(data);
        }

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword() => View();

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Mật khẩu xác nhận không khớp!");
                return View();
            }

            var userData = User.GetUserData();

            bool result = await PartnerDataService.ChangeCustomerPasswordAsync(
                                userData.Email,
                                CryptHelper.HashMD5(oldPassword),
                                CryptHelper.HashMD5(newPassword));

            if (result)
            {
                TempData["Message"] = "Đổi mật khẩu thành công!";

                return RedirectToAction("ChangePassword");
            }

            ModelState.AddModelError("oldPassword", "Mật khẩu cũ không chính xác!");
            return View();
        }

        #endregion
    }
}