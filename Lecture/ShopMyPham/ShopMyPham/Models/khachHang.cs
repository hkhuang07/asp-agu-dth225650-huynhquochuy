using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopMyPham.Models
{
    [Table("KHACHHANG")]
    public class KhachHang
    {
        [Key]
        public int MaKH { get; set; }

        [Required]
        [StringLength(100)]
        public string Ten { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string DienThoai { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string MatKhau { get; set; } = null!;


        // Navigation
        public virtual ICollection<HoaDon>? HoaDons { get; set; }
        public virtual ICollection<DiaChi>? DiaChis { get; set; }
    }
}
