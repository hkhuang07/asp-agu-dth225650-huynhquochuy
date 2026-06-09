using System.ComponentModel.DataAnnotations;

namespace ShopMyPham.Models
{
    public class ChucVu
    {
       
        [Key]  // ⚠️ Thêm dòng này
        public int MaCV { get; set; }

        public string? Ten { get; set; }
        public string? MoTa { get; set; }
    }

}

