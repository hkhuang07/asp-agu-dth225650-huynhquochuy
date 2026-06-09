using System;
using System.ComponentModel.DataAnnotations;

namespace ShopMyPham.Models
{
    public class BaoHanh
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Số điện thoại mua hàng")]
        [StringLength(20)]
        public string DienThoai { get; set; }

        [Required]
        [Display(Name = "Sản phẩm")]
        [StringLength(100)]
        public string SanPham { get; set; }

        [Display(Name = "Số Serial/ Mã đơn hàng")]
        [StringLength(500)]
        public string Serial { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string GhiChu { get; set; }

        [Display(Name = "Ngày gửi")]
        public DateTime NgayGui { get; set; }

        [Display(Name = "Mã xác nhận")]
        [StringLength(100)]
        public string MaXacNhan { get; set; }
    }




    }