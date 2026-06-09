using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopMyPham.Models
{
    [Table("NHANVIEN")]
    public class NhanVien
    {
        [Key]
        public int MaNV { get; set; }

        [Required]
        [StringLength(100)]
        public string Ten { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string DienThoai { get; set; } = null!;

        [StringLength(50)]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? MatKhau { get; set; }

        [Required]
        public int MaCV { get; set; }

        // Navigation property
        [ForeignKey("MaCV")]
        public virtual ChucVu? ChucVu { get; set; }
    }
}
