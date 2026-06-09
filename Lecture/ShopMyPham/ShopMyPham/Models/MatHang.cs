using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopMyPham.Models
{
    [Table("MATHANG")]
    public class MatHang
    {
        [Key]
        public int MaMH { get; set; }

        [Required]
        [StringLength(100)]
        public string Ten { get; set; } = null!;

        [Required]
        public int GiaGoc { get; set; }

        [Required]
        public int GiaBan { get; set; }

        [Required]
        public short SoLuong { get; set; }

        [StringLength(1000)]
        public string? MoTa { get; set; }

        [StringLength(255)]
        public string? Hinh { get; set; }

        [Required]
        public int MaDM { get; set; }

        public bool IsHot { get; set; }  // Đánh dấu sản phẩm nổi bật

        public int? LuotXem { get; set; }
        public int? LuotMua { get; set; }
        
        // Navigation: Danh mục chứa mặt hàng
        [ForeignKey("MaDM")]
        public virtual DanhMuc? DanhMuc { get; set; }

        // Navigation: Danh sách chi tiết hóa đơn chứa mặt hàng
        public virtual ICollection<CTHoaDon>? CTHoaDons { get; set; }    }
}
