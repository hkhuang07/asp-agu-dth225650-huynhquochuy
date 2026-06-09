using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopMyPham.Data;
using ShopMyPham.Models;

namespace ShopMyPham.Controllers
{
    public class MatHangsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MatHangsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: MatHangs
        [HttpGet]
        public async Task<IActionResult> Index(string maDM, string keyword)
        {
            var danhMucs = await _context.DanhMuc.ToListAsync();
            ViewBag.DanhMucs = danhMucs;
            ViewBag.SelectedMaDM = maDM;

            var query = _context.MatHang.Include(m => m.DanhMuc).AsQueryable();

            if (!string.IsNullOrEmpty(maDM) && int.TryParse(maDM, out int maDMInt))
            {
                query = query.Where(m => m.MaDM == maDMInt);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(m => m.Ten.Contains(keyword));
            }

            return View(await query.ToListAsync());
        }


        // GET: MatHangs/Create
        public IActionResult Create()
        {
            ViewData["MaDM"] = new SelectList(_context.DanhMuc, "MaDM", "Ten");
            return View();
        }

        // POST: MatHangs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MatHang matHang, IFormFile HinhUpload)
        {
            if (ModelState.IsValid)
            {
                if (HinhUpload != null && HinhUpload.Length > 0)
                {
                    // Lấy tên file
                    string fileName = Path.GetFileName(HinhUpload.FileName);
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    // Tạo thư mục nếu chưa tồn tại
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    // Lưu ảnh vào thư mục
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await HinhUpload.CopyToAsync(stream);
                    }

                    // Gán tên file cho sản phẩm
                    matHang.Hinh = fileName;
                }

                _context.Add(matHang);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["MaDM"] = new SelectList(_context.DanhMuc, "MaDM", "Ten", matHang.MaDM);
            return View(matHang);
        }

        // Các action khác giữ nguyên
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var matHang = await _context.MatHang
                .Include(m => m.DanhMuc)
                .FirstOrDefaultAsync(m => m.MaMH == id);
            if (matHang == null) return NotFound();

            return View(matHang);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var matHang = await _context.MatHang.FindAsync(id);
            if (matHang == null) return NotFound();

            ViewData["MaDM"] = new SelectList(_context.DanhMuc, "MaDM", "Ten", matHang.MaDM);
            return View(matHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MatHang matHang)
        {
            if (id != matHang.MaMH) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(matHang);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MatHangExists(matHang.MaMH)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["MaDM"] = new SelectList(_context.DanhMuc, "MaDM", "Ten", matHang.MaDM);
            return View(matHang);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var matHang = await _context.MatHang
                .Include(m => m.DanhMuc)
                .FirstOrDefaultAsync(m => m.MaMH == id);
            if (matHang == null) return NotFound();

            return View(matHang);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var matHang = await _context.MatHang.FindAsync(id);
            if (matHang != null)
            {
                _context.MatHang.Remove(matHang);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool MatHangExists(int id)
        {
            return _context.MatHang.Any(e => e.MaMH == id);
        }
        public IActionResult TimKiem(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return RedirectToAction("Index");

            var ketQua = _context.MatHang
                .Where(m => m.Ten.Contains(query))
                .ToList();

            return View("Index", ketQua);
        }
       

    }

}
