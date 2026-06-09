using System.ComponentModel.DataAnnotations;

namespace ShopMyPham.Models
{
    public class BaoHanhViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Display(Name = "Số điện thoại mua hàng")]
        [StringLength(20)]
        public string DienThoai { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sản phẩm")]
        [Display(Name = "Sản phẩm")]
        [StringLength(100)]
        public string SanPham { get; set; }

        [Display(Name = "Số Serial/ Mã đơn hàng")]
        [StringLength(500)]
        public string Serial { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string GhiChu { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã xác nhận")]
        [Display(Name = "Mã xác nhận")]
        [StringLength(100)]
        public string MaXacNhan { get; set; }
    }
}
