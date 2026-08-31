using Microsoft.EntityFrameworkCore;
using GameBoyWebApi.Entities;

namespace GameBoyWebApi.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Jatek> Jatekok { get; set; }
    }
}