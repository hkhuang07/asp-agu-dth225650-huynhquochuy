using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShopMyPham.Models;

namespace ShopMyPham.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<ShopMyPham.Models.ChucVu> ChucVu { get; set; } = default!;
        public DbSet<ShopMyPham.Models.CTHoaDon> CTHoaDon { get; set; } = default!;
        public DbSet<ShopMyPham.Models.DanhMuc> DanhMuc { get; set; } = default!;
        public DbSet<ShopMyPham.Models.DiaChi> DiaChi { get; set; } = default!;
        public DbSet<ShopMyPham.Models.HoaDon> HoaDon { get; set; } = default!;
        public DbSet<ShopMyPham.Models.KhachHang> KhachHang { get; set; } = default!;
        public DbSet<ShopMyPham.Models.MatHang> MatHang { get; set; } = default!;
        public DbSet<ShopMyPham.Models.NhanVien> NhanVien { get; set; } = default!;
        public DbSet<ShopMyPham.Models.HoTroKhachHang> HoTroKhachHang { get; set; } = default!;
        public DbSet<ShopMyPham.Models.BaoHanh> BaoHanh { get; set; } = default!;
     

    }
}
