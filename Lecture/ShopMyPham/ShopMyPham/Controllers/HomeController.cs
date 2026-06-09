using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopMyPham.Data;
using ShopMyPham.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace ShopMyPham.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Trang chính: Hiển thị sản phẩm nổi bật
        public async Task<IActionResult> Index()
        {
            var sanPhamNoiBat = await _context.MatHang
                .Where(m => m.IsHot == true)
                .ToListAsync();

            return View(sanPhamNoiBat);
        }

        // Trang cửa hàng: Hiển thị danh sách địa chỉ và khách hàng liên quan
        public async Task<IActionResult> CuaHang()
        {
            var diaChis = await _context.DiaChi
                .Include(d => d.KhachHang)
                .ToListAsync();

            return View(diaChis);
        }

        // Trang hỗ trợ khách hàng: Hiển thị thông tin hỗ trợ sắp xếp theo ngày cập nhật giảm dần
        public async Task<IActionResult> HoTroKhachHang()
        {
            var hoTros = await _context.HoTroKhachHang
                .OrderByDescending(h => h.NgayCapNhat)
                .ToListAsync();

            return View(hoTros);
        }

        // Trang giới thiệu
        public IActionResult GioiThieu()
        {
            return View();
        }

        // Trang chính sách bảo mật
        public IActionResult Privacy()
        {
            return View();
        }

        // Trang lỗi
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
