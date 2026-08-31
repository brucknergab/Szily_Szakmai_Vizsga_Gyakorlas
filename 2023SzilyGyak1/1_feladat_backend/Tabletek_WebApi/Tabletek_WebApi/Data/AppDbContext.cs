using Microsoft.EntityFrameworkCore;
using Tabletek_WebApi.Entities;

namespace Tabletek_WebApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Tablet> Tabletek { get; set; }

    }
}