using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QL_Sach.Data;
using QL_Sach.Models;
using System;
using System.Threading.Tasks;

namespace QL_Sach.Controllers
{
    public class SachViewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SachViewController(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // GET: SachView
        public async Task<IActionResult> Index()
        {
            if (_context == null || _context.Sach == null)
            {
                return NotFound();
            }

            var sachs = await _context.Sach
                .Include(s => s.TheLoai)
                .ToListAsync();

            return View(sachs);
        }

        // GET: SachView/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Sach == null)
            {
                return NotFound();
            }

            var sach = await _context.Sach
                .Include(s => s.TheLoai)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sach == null)
            {
                return NotFound();
            }

            return View(sach);
        }
    }
}
