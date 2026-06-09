using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopMyPham.Models
{
    [Table("HOADON")]
    public class HoaDon
    {
        [Key]
        public int MaHD { get; set; }

        [Required]
        public int MaKH { get; set; }

        [Required]
        public DateTime Ngay { get; set; }

        public int? TongTien { get; set; }

        public int? TrangThai { get; set; }

        // Navigation: liên kết với KhachHang (tuỳ chọn)
        [ForeignKey("MaKH")]
        public virtual KhachHang? KhachHang { get; set; }

        // Navigation: danh sách chi tiết hóa đơn
        public virtual ICollection<CTHoaDon>? CTHoaDons { get; set; }
    }
}
