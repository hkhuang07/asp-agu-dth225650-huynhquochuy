using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopMyPham.Data;
using ShopMyPham.Models;

namespace ShopMyPham.Controllers
{
    public class BaoHanhsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BaoHanhsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BaoHanhs
        public async Task<IActionResult> Index()
        {
            return View(await _context.BaoHanh.ToListAsync());
        }

        // GET: BaoHanhs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BaoHanhs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DienThoai,SanPham,Serial,GhiChu,MaXacNhan")] BaoHanh baoHanh)
        {
            if (ModelState.IsValid)
            {
                baoHanh.NgayGui = DateTime.Now; // Thiết lập ngày gửi tự động
                _context.Add(baoHanh);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(baoHanh);
        }

        // GET: BaoHanhs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var baoHanh = await _context.BaoHanh
                .FirstOrDefaultAsync(m => m.Id == id);
            if (baoHanh == null)
            {
                return NotFound();
            }

            return View(baoHanh);
        }

        // GET: BaoHanhs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var baoHanh = await _context.BaoHanh.FindAsync(id);
            if (baoHanh == null)
            {
                return NotFound();
            }
            return View(baoHanh);
        }

        // POST: BaoHanhs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DienThoai,SanPham,Serial,GhiChu,NgayGui,MaXacNhan")] BaoHanh baoHanh)
        {
            if (id != baoHanh.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(baoHanh);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BaoHanhExists(baoHanh.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(baoHanh);
        }

        // GET: BaoHanhs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var baoHanh = await _context.BaoHanh
                .FirstOrDefaultAsync(m => m.Id == id);
            if (baoHanh == null)
            {
                return NotFound();
            }

            return View(baoHanh);
        }

        // POST: BaoHanhs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var baoHanh = await _context.BaoHanh.FindAsync(id);
            if (baoHanh != null)
            {
                _context.BaoHanh.Remove(baoHanh);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BaoHanhExists(int id)
        {
            return _context.BaoHanh.Any(e => e.Id == id);
        }
    }
}
