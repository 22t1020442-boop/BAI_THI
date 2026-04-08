using Newtonsoft.Json;

namespace SV22T1020442.Shop.AppCodes
{
    public static class CookieHelper
    {
        public static void Set<T>(HttpResponse response, string key, T value, int days = 30)
        {
            var options = new CookieOptions { Expires = DateTime.Now.AddDays(days), HttpOnly = true };
            response.Cookies.Append(key, JsonConvert.SerializeObject(value), options);
        }

        public static T? Get<T>(HttpRequest request, string key)
        {
            var cookie = request.Cookies[key];
            return cookie == null ? default : JsonConvert.DeserializeObject<T>(cookie);
        }

        public static void Remove(HttpResponse response, string key)
        {
            response.Cookies.Delete(key);
        }
    }
}