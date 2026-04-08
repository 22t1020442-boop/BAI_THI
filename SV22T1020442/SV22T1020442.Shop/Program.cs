using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();

// 1. Cấu hình Authentication bằng Cookie cho Customer
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(option =>
    {
        option.Cookie.Name = "Thaone.CustomerAuth";
        option.LoginPath = "/Account/Login";
        option.AccessDeniedPath = "/Account/AccessDenied";
        option.ExpireTimeSpan = TimeSpan.FromDays(30);
    });

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); // Bật Authentication
app.UseAuthorization();  // Bật Authorization

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 2. Khởi tạo BusinessLayer
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB");
SV22T1020442.BusinessLayers.Configuration.Initialize(connectionString);

app.Run();