using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShopMyPham.Models
{
    [Table("DANHMUC")]
    public class DanhMuc
    {
        [Key]
        public int MaDM { get; set; }

        [Required]
        [StringLength(100)]
        public string Ten { get; set; } = null!;
    }
}
