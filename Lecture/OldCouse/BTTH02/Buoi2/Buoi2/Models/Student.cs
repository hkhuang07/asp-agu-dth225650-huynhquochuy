using System.ComponentModel.DataAnnotations;

namespace Buoi2.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Display(Name = "Mã số")]
        [StringLength(9)]
        [Required (ErrorMessage ="Mã số không được trống")]
        public string? Code { get; set; }

        [Display(Name = "Họ tên")]
        [StringLength(50, MinimumLength = 2)]
        [Required(ErrorMessage = "Tên không được trống")]
        public string? Name { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Ngày sinh không được trống")]
        public DateTime Birth {  get; set; }

        public string Email { get; set; }
    }
}
