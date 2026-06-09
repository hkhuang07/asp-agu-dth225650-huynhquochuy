namespace ShopMyPham.Models
{
    public class HoTroKhachHang
    {
        public int Id { get; set; }

        public string TieuDe { get; set; }     // Ví dụ: "Đặt hàng", "Vận chuyển", v.v.

        public string NoiDung { get; set; }    // Nội dung mô tả chi tiết hoặc câu trả lời

        public DateTime NgayCapNhat { get; set; }
    }
}
