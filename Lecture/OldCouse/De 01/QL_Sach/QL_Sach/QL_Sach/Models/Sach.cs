using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace QL_Sach.Models
{
    public class Sach
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sách.")]
        [Display(Name = "Tên sách")]
        public string? TenSach { get; set; }

        [Display(Name = "Giá bán")]
        public decimal GiaBan { get; set; }

        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        [Display(Name = "Nhà xuất bản")]
        public string? NhaXuatBan { get; set; }

        [Display(Name = "Thể loại")]
        public int TheLoaiId { get; set; }
        public TheLoai? TheLoai { get; set; } // Quan hệ nhiều-1 với THỂ LOẠI

        [Display(Name = "Hình ảnh")]
        public string? Hinh { get; set; }
    }
}
