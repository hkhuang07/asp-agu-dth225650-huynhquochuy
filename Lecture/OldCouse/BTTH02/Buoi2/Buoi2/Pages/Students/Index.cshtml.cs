using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Buoi2.Data;
using Buoi2.Models;

namespace Buoi2.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly Buoi2.Data.Buoi2Context _context;

        public IndexModel(Buoi2.Data.Buoi2Context context)
        {
            _context = context;
        }

        public IList<Student> Student { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Student = await _context.Student.ToListAsync();
        }
    }
}
