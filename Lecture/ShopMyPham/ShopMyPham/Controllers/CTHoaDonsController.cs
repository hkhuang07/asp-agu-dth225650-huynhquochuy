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
    public class CTHoaDonsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CTHoaDonsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CTHoaDons
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CTHoaDon.Include(c => c.HoaDon).Include(c => c.MatHang);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: CTHoaDons/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cTHoaDon = await _context.CTHoaDon
                .Include(c => c.HoaDon)
                .Include(c => c.MatHang)
                .FirstOrDefaultAsync(m => m.MaCTHD == id);
            if (cTHoaDon == null)
            {
                return NotFound();
            }

            return View(cTHoaDon);
        }

        // GET: CTHoaDons/Create
        public IActionResult Create()
        {
            ViewData["MaHD"] = new SelectList(_context.Set<HoaDon>(), "MaHD", "MaHD");
            ViewData["MaMH"] = new SelectList(_context.Set<MatHang>(), "MaMH", "Ten");
            return View();
        }

        // POST: CTHoaDons/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaCTHD,MaHD,MaMH,DonGia,SoLuong,ThanhTien")] CTHoaDon cTHoaDon)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTHoaDon);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaHD"] = new SelectList(_context.Set<HoaDon>(), "MaHD", "MaHD", cTHoaDon.MaHD);
            ViewData["MaMH"] = new SelectList(_context.Set<MatHang>(), "MaMH", "Ten", cTHoaDon.MaMH);
            return View(cTHoaDon);
        }

        // GET: CTHoaDons/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cTHoaDon = await _context.CTHoaDon.FindAsync(id);
            if (cTHoaDon == null)
            {
                return NotFound();
            }
            ViewData["MaHD"] = new SelectList(_context.Set<HoaDon>(), "MaHD", "MaHD", cTHoaDon.MaHD);
            ViewData["MaMH"] = new SelectList(_context.Set<MatHang>(), "MaMH", "Ten", cTHoaDon.MaMH);
            return View(cTHoaDon);
        }

        // POST: CTHoaDons/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaCTHD,MaHD,MaMH,DonGia,SoLuong,ThanhTien")] CTHoaDon cTHoaDon)
        {
            if (id != cTHoaDon.MaCTHD)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTHoaDon);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTHoaDonExists(cTHoaDon.MaCTHD))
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
            ViewData["MaHD"] = new SelectList(_context.Set<HoaDon>(), "MaHD", "MaHD", cTHoaDon.MaHD);
            ViewData["MaMH"] = new SelectList(_context.Set<MatHang>(), "MaMH", "Ten", cTHoaDon.MaMH);
            return View(cTHoaDon);
        }

        // GET: CTHoaDons/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cTHoaDon = await _context.CTHoaDon
                .Include(c => c.HoaDon)
                .Include(c => c.MatHang)
                .FirstOrDefaultAsync(m => m.MaCTHD == id);
            if (cTHoaDon == null)
            {
                return NotFound();
            }

            return View(cTHoaDon);
        }

        // POST: CTHoaDons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cTHoaDon = await _context.CTHoaDon.FindAsync(id);
            if (cTHoaDon != null)
            {
                _context.CTHoaDon.Remove(cTHoaDon);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTHoaDonExists(int id)
        {
            return _context.CTHoaDon.Any(e => e.MaCTHD == id);
        }
    }
}
