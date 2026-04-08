using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020442.BusinessLayers;
using SV22T1020442.Shop.AppCodes;
using SV22T1020442.Shop.Models;

namespace SV22T1020442.Shop.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private const string CART_KEY = "ThaoneCart";

        public IActionResult Index() => View(GetCart());

        [HttpPost]
        public async Task<IActionResult> Add(int id, int quantity = 1)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(m => m.ProductID == id);

            if (item == null)
            {
                var p = await CatalogDataService.GetProductAsync(id);
                if (p != null) cart.Add(new CartItem
                {
                    ProductID = id,
                    ProductName = p.ProductName,
                    Photo = p.Photo,
                    Quantity = quantity,
                    SalePrice = p.Price
                });
            }
            else { item.Quantity += quantity; }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(m => m.ProductID == id);
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        // Hàm xóa sạch giỏ hàng
        public IActionResult Clear()
        {
            SV22T1020442.Shop.AppCodes.CookieHelper.Remove(Response, "ThaoneCart");

            return RedirectToAction("Index");
        }

        public IActionResult Update(int id, int quantity)
        {
            if (quantity <= 0) return RedirectToAction("Remove", new { id = id });

            var cart = SV22T1020442.Shop.AppCodes.CookieHelper.Get<List<CartItem>>(Request, "ThaoneCart");
            if (cart != null)
            {
                var item = cart.FirstOrDefault(m => m.ProductID == id);
                if (item != null)
                {
                    item.Quantity = quantity; // Cập nhật số lượng mới
                    SV22T1020442.Shop.AppCodes.CookieHelper.Set(Response, "ThaoneCart", cart, 365);
                }
            }
            return RedirectToAction("Index");
        }

        private List<CartItem> GetCart() => CookieHelper.Get<List<CartItem>>(Request, CART_KEY) ?? new List<CartItem>();
        private void SaveCart(List<CartItem> cart) => CookieHelper.Set(Response, CART_KEY, cart);
    }
}