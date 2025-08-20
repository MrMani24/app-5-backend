using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using app_5_backend.Entites;
using Microsoft.EntityFrameworkCore;

namespace app_5_backend.DBContextes
{
    public class App5DB : DbContext
    {
        public DbSet<Member> Members { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(@"Data source=DBFiles\app5db.sqlite");
        }
    }
}