using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Buoi2.Models;

namespace Buoi2.Data
{
    public class Buoi2Context : DbContext
    {
        public Buoi2Context (DbContextOptions<Buoi2Context> options)
            : base(options)
        {
        }

        public DbSet<Buoi2.Models.Student> Student { get; set; } = default!;
    }
}
