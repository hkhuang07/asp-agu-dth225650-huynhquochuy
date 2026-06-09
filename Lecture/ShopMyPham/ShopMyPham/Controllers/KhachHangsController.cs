using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ShopMyPham.Data;
using ShopMyPham.Models;
using ShopMyPham.ViewModels;

namespace ShopMyPham.Controllers
{
    public class KhachHangController : Controller
    {
        private readonly ApplicationDbContext _db;

        public KhachHangController(ApplicationDbContext context)
        {
            _db = context;
        }

        // ===================== HIỂN THỊ SẢN PHẨM =====================
        public async Task<IActionResult> Index(int? madm)
        {
            var danhSach = _db.MatHang.Include(m => m.DanhMuc).AsQueryable();
            if (madm.HasValue)
                danhSach = danhSach.Where(m => m.MaDM == madm.Value);

            return View(await danhSach.ToListAsync());
        }

        // ===================== GIỎ HÀNG =====================

        private List<GioHang> DocGioHang()
        {
            var json = HttpContext.Session.GetString("shopcart");
            return json != null
                ? JsonConvert.DeserializeObject<List<GioHang>>(json) ?? new List<GioHang>()
                : new List<GioHang>();
        }

        private void LuuGioHang(List<GioHang> gio)
        {
            var json = JsonConvert.SerializeObject(gio);
            HttpContext.Session.SetString("shopcart", json);
        }

        private void XoaGioHang()
        {
            HttpContext.Session.Remove("shopcart");
        }

        public async Task<IActionResult> ThemVaoGio(int id)
        {
            var mh = await _db.MatHang.FirstOrDefaultAsync(m => m.MaMH == id);
            if (mh == null) return NotFound("Không tìm thấy sản phẩm!");

            var gio = DocGioHang();
            var item = gio.FirstOrDefault(x => x.MatHang.MaMH == id);
            if (item != null)
                item.SoLuong++;
            else
                gio.Add(new GioHang { MatHang = mh, SoLuong = 1 });

            LuuGioHang(gio);
            return RedirectToAction(nameof(XemGioHang));
        }

        public IActionResult XemGioHang()
        {
            return View(DocGioHang());
        }

        [HttpPost]
        public IActionResult CapNhatSoLuong(int id, int soLuong)
        {
            var gio = DocGioHang();
            var item = gio.FirstOrDefault(x => x.MatHang.MaMH == id);
            if (item != null)
                item.SoLuong = soLuong;

            LuuGioHang(gio);
            return RedirectToAction(nameof(XemGioHang));
        }

        public IActionResult XoaKhoiGio(int id)
        {
            var gio = DocGioHang();
            var item = gio.FirstOrDefault(x => x.MatHang.MaMH == id);
            if (item != null)
                gio.Remove(item);

            LuuGioHang(gio);
            return RedirectToAction(nameof(XemGioHang));
        }

        // ===================== ĐẶT HÀNG =====================

        public IActionResult CheckOut()
        {
            var gio = DocGioHang();
            if (gio.Count == 0)
                return RedirectToAction(nameof(Index));

            return View(gio);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBill(string email, string hoten, string dienthoai, string diachi)
        {
            // Nếu khách đã đăng nhập thì lấy từ session, ngược lại thêm mới
            var kh = _db.KhachHang.FirstOrDefault(k => k.Email == email);
            if (kh == null)
            {
                kh = new KhachHang
                {
                    Email = email,
                    Ten = hoten,
                    DienThoai = dienthoai,
                    MatKhau = ""
                };
                _db.KhachHang.Add(kh);
                await _db.SaveChangesAsync();
            }

            var hd = new HoaDon
            {
                MaKH = kh.MaKH,
                Ngay = DateTime.Now,
                TrangThai = 0
            };
            _db.HoaDon.Add(hd);
            await _db.SaveChangesAsync();

            var gio = DocGioHang();
            int tongTien = 0;

            foreach (var item in gio)
            {
                int thanhTien = item.MatHang.GiaBan * item.SoLuong;
                tongTien += thanhTien;

                var ct = new CTHoaDon
                {
                    MaHD = hd.MaHD,
                    MaMH = item.MatHang.MaMH,
                    DonGia = item.MatHang.GiaBan,
                    SoLuong = item.SoLuong,
                    ThanhTien = thanhTien
                };
                _db.CTHoaDon.Add(ct);
            }

            hd.TongTien = tongTien;
            _db.HoaDon.Update(hd);
            await _db.SaveChangesAsync();

            XoaGioHang();
            return View("DonHangThanhCong", hd);
        }

        // ===================== ĐĂNG KÝ =====================

        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DangKy(DangKyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_db.KhachHang.Any(k => k.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
                return View(model);
            }

            var kh = new KhachHang
            {
                Email = model.Email,
                Ten = model.Ten,
                DienThoai = model.DienThoai,
                MatKhau = BCrypt.Net.BCrypt.HashPassword(model.MatKhau)
            };

            _db.KhachHang.Add(kh);
            await _db.SaveChangesAsync();

            HttpContext.Session.SetString("khachhang", kh.Email);
            return RedirectToAction("Index");
        }

        // ===================== ĐĂNG NHẬP =====================

        [HttpGet]
        public IActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DangNhap(string email, string matkhau)
        {
            var kh = await _db.KhachHang.FirstOrDefaultAsync(k => k.Email == email);
            if (kh != null && BCrypt.Net.BCrypt.Verify(matkhau, kh.MatKhau))
            {
                HttpContext.Session.SetString("khachhang", kh.Email);
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View();
        }

        // ===================== ĐĂNG XUẤT =====================

        public IActionResult DangXuat()
        {
            HttpContext.Session.Remove("khachhang");
            return RedirectToAction("Index");
        }
    }
}
