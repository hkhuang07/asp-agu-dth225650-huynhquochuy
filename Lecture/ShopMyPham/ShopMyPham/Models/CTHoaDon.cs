using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShopMyPham.Models
{
    [Table("CTHOADON")]
        public class CTHoaDon
        {
            [Key]
            public int MaCTHD { get; set; }

            [Required]
            public int MaHD { get; set; }

            [Required]
            public int MaMH { get; set; }

            [Required]
            public int DonGia { get; set; }

            [Required]
            public int SoLuong { get; set; }

            [Required]
            public int ThanhTien { get; set; }

            // Liên kết navigation (tùy bạn có cần dùng hay không)
            [ForeignKey("MaHD")]
            public virtual HoaDon? HoaDon { get; set; }

            [ForeignKey("MaMH")]
            public virtual MatHang? MatHang { get; set; }
        }
    }


