using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QL_Sach.Data;
using QL_Sach.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace QL_Sach.Controllers
{
    public class SachsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SachsController(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // GET: Sachs/Create
        public IActionResult Create()
        {
            ViewData["TheLoaiId"] = new SelectList(_context.TheLoai, "Id", "Ten");
            return View();
        }

        // POST: Sachs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile Hinh, [Bind("Id,TenSach,Gia,MoTa,NhaXuatBan,TheLoaiId")] Sach sach)
        {
            if (ModelState.IsValid)
            {
                sach.Hinh = Upload(Hinh);

                _context.Add(sach);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "SachView");
            }

            ViewData["TheLoaiId"] = new SelectList(_context.TheLoai, "Id", "Ten", sach.TheLoaiId);
            return View(sach);
        }


        // Hàm xử lý upload hình ảnh
        private string? Upload(IFormFile file)
        {
            string? uploadFileName = null;
            if (file != null && file.Length > 0)
            {
                // Tạo tên file duy nhất
                uploadFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                // Tạo thư mục nếu chưa có
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var path = Path.Combine(folderPath, uploadFileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
            }
            return uploadFileName;
        }
    }
}
