using Microsoft.EntityFrameworkCore;
using ShopMyPham.Data; // namespace DbContext
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http; // để dùng session
using Newtonsoft.Json;
using ShopMyPham.Models;

var builder = WebApplication.CreateBuilder(args);

// ================== CẤU HÌNH DỊCH VỤ ==================

// Kết nối CSDL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Thêm dịch vụ MVC, Session và truy cập HTTP Context
builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // bật session
builder.Services.AddHttpContextAccessor();

// Cấu hình mã hóa mật khẩu cho KhachHang
builder.Services.AddScoped<IPasswordHasher<KhachHang>, PasswordHasher<KhachHang>>();

// ================== XÂY DỰNG ỨNG DỤNG ==================

var app = builder.Build();

// ================== CẤU HÌNH PIPELINE ==================

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // PHẢI gọi trước UseAuthorization nếu có dùng Session
app.UseAuthorization();

// ================== CẤU HÌNH ĐIỂM BẮT ĐẦU ==================

// Route mặc định chuyển về KhachHang/Index (trang khách)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
