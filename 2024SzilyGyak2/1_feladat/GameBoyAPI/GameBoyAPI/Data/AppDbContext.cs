using GameBoyAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameBoyAPI.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Jatek> Jatekok { get; set; }

    }
}