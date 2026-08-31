using GameboyApi.Entities;
using Microsoft.EntityFrameworkCore;


namespace GameboyApi.Data
{
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Game> Games { get; set; }
    }
}
