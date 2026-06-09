using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QL_Sach.Data;
using System;
using System.Linq;

namespace QL_Sach.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                if (context == null || context.TheLoai == null || context.Sach == null)
                {
                    throw new ArgumentNullException("Null DBContext");
                }

                if (context.TheLoai.Any())
                {
                    return;
                }

                // Thêm dữ liệu mẫu cho THỂ LOẠI
                var theLoais = new TheLoai[]
                {
                    new TheLoai { Id = 1, Ten = "Công nghệ thông tin" },
                    new TheLoai { Id = 2, Ten = "Kỹ năng sống" }
                };
                context.TheLoai.AddRange(theLoais);

                // Thêm dữ liệu mẫu cho SÁCH
                var sachs = new Sach[]
                {
                    new Sach { Id = 1, TenSach = "Kỹ thuật lập trình C căn bản và nâng cao", GiaBan = 135000, MoTa = "Ngôn ngữ lập trình C là môn học cơ sở trong chương trình đào tạo kỹ sư, cử nhân tin học của nhiều trường đại học.", NhaXuatBan = "NXB Bách khoa Hà Nội", TheLoaiId = 1, Hinh = "c1.jpg" },
                    new Sach { Id = 2, TenSach = "Arduino và lập trình IoT", GiaBan = 162000, MoTa = "Arduino và lập trình IoT gồm 3 phần: Tổng quan về hệ thống nhúng, drduino và cảm biến; lập trình IoT với Arduino và ESP8266.", NhaXuatBan = "NXB Thanh niên", TheLoaiId = 1, Hinh = "c2.jpg" },
                    new Sach { Id = 3, TenSach = "Python cơ bản", GiaBan = 95000, MoTa = "Python là ngôn ngữ lập trình dễ tiếp thu, phù hợp với những ai lần đầu tiếp xúc với ngôn ngữ lập trình máy tính.", NhaXuatBan = "NXB Đại học Quốc gia TP HCM", TheLoaiId = 1, Hinh = "c3.jpg" },
                    new Sach { Id = 4, TenSach = "Nguyên lý Hệ quản trị cơ sở dữ liệu", GiaBan = 160000, MoTa = "Dữ liệu rất quan trọng trong hầu hết các tổ chức, nên các nhà khoa học máy tính đã phát triển nhiều khái niệm, nguyên lý và kỹ thuật cho việc quản lý dữ liệu.", NhaXuatBan = "NXB Đại học Quốc gia TP HCM", TheLoaiId = 1, Hinh = "c4.jpg" },
                    new Sach { Id = 5, TenSach = "Đời ngắn đừng ngủ dài", GiaBan = 75000, MoTa = "Mọi lựa chọn đều giá trị. Mọi bước đi đều quan trọng. Người tràn đầy nhiệt huyết và tận tâm với việc mình làm không bao giờ bị chối bỏ.", NhaXuatBan = "NXB Trẻ", TheLoaiId = 2, Hinh = "k1.jpg" },
                    new Sach { Id = 6, TenSach = "Đừng lựa chọn an nhàn khi còn trẻ", GiaBan = 99000, MoTa = "Thanh xuân là khoảng thời gian đẹp đẽ nhất trong đời, cũng là những năm tháng then chốt có thể quyết định tương lai của một người.", NhaXuatBan = "NXB Thế giới", TheLoaiId = 2, Hinh = "k2.jpg" },
                    new Sach { Id = 7, TenSach = "Tuổi trẻ đáng giá bao nhiêu", GiaBan = 90000, MoTa = "Hãy làm những điều bạn thích. Hãy đi theo tiếng nói trái tim. Hãy sống theo cách bạn cho là mình nên sống.", NhaXuatBan = "NXB Hội nhà văn", TheLoaiId = 2, Hinh = "k3.jpg" }
                };
                context.Sach.AddRange(sachs);

                context.SaveChanges();
            }
        }
    }
}