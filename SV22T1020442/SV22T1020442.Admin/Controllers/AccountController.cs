using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020442.BusinessLayers;
using SV22T1020442.Models.Security;
using System.Threading.Tasks;
using SV22T1020442.Admin;

namespace SV22T1020442.Admin.Controllers
{
    /// <summary>
    /// CUng cấp các chức năng quản lý liên quan đến tài khoản người dùng
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Đăng nhập tài khoản người dùng
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {

            ViewBag.UserName = username;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                return View();
            }

            // Mã hoá MD5 mật khẩu 
            string hashedPassword = CryptHelper.HashMD5(password);

            // Kiểm tra username và hashedPassword với cơ sở dữ liệu
            var userAccount = await SecurityDataService.AuthorizeAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View();
            }

            // Chặn ngay nếu là Customer (Khách hàng không được vào Admin)
            if (userAccount.RoleNames == "Customer" || string.IsNullOrEmpty(userAccount.RoleNames))
            {
                ModelState.AddModelError("Error", "Tài khoản không có quyền truy cập hệ thống quản trị.");
                return View();
            }

            // Xử lý đăng nhập thành công
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(',').ToList()
            };

            var principal = userData.CreatePrincipal();
            await HttpContext.SignInAsync(principal);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đăng xuất tài khoản người dùng
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Logout()
        {
            try
            {
                HttpContext.Session.Clear();
                await HttpContext.SignOutAsync();
                return RedirectToAction("Login");
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Hệ thống đang xảy ra lỗi, vui lòng thử lại sau");
                return RedirectToAction("Login");
            }
            
        }

        /// <summary>
        /// Thay đỏi mật khẩu cho tài khoản đang đăng nhập
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            ViewBag.Title = "Đổi mật khẩu cá nhân";
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            try
            {
                var userData = User.GetUserData();
                if (userData == null) return RedirectToAction("Login");

                if (string.IsNullOrEmpty(newPassword) || newPassword != confirmPassword)
                {
                    ModelState.AddModelError("", "Mật khẩu mới không khớp hoặc đang để trống");
                    return View();
                }

                string hashedNewPassword = CryptHelper.HashMD5(newPassword);

                // 2. Nếu Service kiểm tra mật khẩu cũ, cũng phải băm mật khẩu cũ luôn
                // string hashedOldPassword = SV22T1020442.BusinessLayers.CryptHelper.HashMD5(oldPassword);

                // Gọi Service với mật khẩu ĐÃ MÃ HÓA
                bool result = await SecurityDataService.ChangePasswordAsync(userData.UserName, hashedNewPassword);

                if (result)
                {
                    // Dùng TempData và Redirect để tránh lỗi Resubmit khi bấm Back/F5
                    TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                    return RedirectToAction("ChangePassword");
                }
                else
                {
                    ModelState.AddModelError("", "Mật khẩu cũ không chính xác hoặc lỗi hệ thống");
                    return View();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
                return View();
            }
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
