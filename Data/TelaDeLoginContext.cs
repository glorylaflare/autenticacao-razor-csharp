using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TelaDeLogin.Models;

namespace TelaDeLogin.Data
{
    public class TelaDeLoginContext : DbContext
    {
        public TelaDeLoginContext (DbContextOptions<TelaDeLoginContext> options)
            : base(options)
        {
        }

        public DbSet<TelaDeLogin.Models.User> User { get; set; } = default!;
    }
}
