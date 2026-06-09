using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopMyPham.Models
{
    [Table("DIACHI")]
    public class DiaChi
    {
        [Key]
        public int MaDC { get; set; }

        [Required]
        public int MaKH { get; set; }

        [Required]
        [StringLength(100)]
        public string Duong { get; set; } = null!;

        [StringLength(50)]
        public string? Phuong { get; set; }

        [StringLength(50)]
        public string? QuanHuyen { get; set; }

        [StringLength(50)]
        public string? TinhThanh { get; set; }

        // Navigation (tuỳ chọn)
        [ForeignKey("MaKH")]
        public virtual KhachHang? KhachHang { get; set; }
    }
}
