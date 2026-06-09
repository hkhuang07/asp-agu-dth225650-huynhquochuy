using System.ComponentModel.DataAnnotations;

namespace QL_Sach.Models
{
    public class TheLoai
    {
        public int Id { get; set; }

        [Display(Name = "Tên thể loại")]
        public string? Ten { get; set; }

        public List<Sach>? Sach { get; set; }
    }

}
