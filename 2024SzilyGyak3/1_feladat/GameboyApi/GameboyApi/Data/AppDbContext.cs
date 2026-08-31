using Microsoft.EntityFrameworkCore;
using GameboyApi.Enitites;

namespace GameboyApi.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Jatek> Jatekok { get; set; }

    }
}