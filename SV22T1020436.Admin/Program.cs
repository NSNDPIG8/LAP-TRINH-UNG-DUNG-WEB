using Microsoft.AspNetCore.Authentication.Cookies;
using SV22T1020436.Admin;
using SV22T1020436.BusinessLayers;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình các dịch vụ MVC và Truy cập HttpContext
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// 2. Cấu hình Session (Lưu trữ giỏ hàng, trạng thái tìm kiếm)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 3. Cấu hình xác thực bằng Cookie (Dùng cho đăng nhập)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "SV22T1020436.Admin.Auth";
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromDays(1);
                });

// 4. Khởi tạo chuỗi kết nối cho Business Layer
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB") ?? "";
Configuration.Initialize(connectionString);

// 5. Đăng ký các dịch vụ Business (Dependency Injection)
builder.Services.AddScoped<IUserAccountService>(provider =>
    new UserAccountService(connectionString));

// Bạn có thể đăng ký thêm các service khác tại đây
// builder.Services.AddScoped<CommonDataService>();

var app = builder.Build();

// 6. Khởi tạo ApplicationContext (Rất quan trọng để các lớp Helper hoạt động)
ApplicationContext.Configure
(
    app.Services.GetRequiredService<IHttpContextAccessor>(),
    app.Services.GetRequiredService<IWebHostEnvironment>(),
    app.Configuration
);

// 7. Cấu hình HTTP Request Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Cho phép truy cập css, js, images trong wwwroot

app.UseRouting();

app.UseSession(); // Phải đặt trước UseAuthorization

app.UseAuthentication(); // Phải có để hệ thống hiểu ai đang đăng nhập
app.UseAuthorization();  // Kiểm tra quyền truy cập

// 8. Cấu hình Route cho Controller
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();