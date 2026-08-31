using Microsoft.EntityFrameworkCore;
using Tabletek_WebApi.Entities;
using Tabletek_WebApi.Interfaces;

namespace Tabletek_WebApi.Data
{
    public class TabletRepository(AppDbContext context) : ITabletRepository
    {
        public async Task<IEnumerable<Tablet>> GetAllRepo()
        {
            return await context.Tabletek.ToListAsync();
        }

        public async Task<Tablet?> GetByIdRepo(int id)
        {
            return await context.Tabletek.FindAsync(id);
        }

        public async Task<IEnumerable<Tablet>> GetTypeRepo(string gyarto)
        {
            return await context.Tabletek.Where(t => t.Gyarto == gyarto).ToListAsync();
        }
    }
}