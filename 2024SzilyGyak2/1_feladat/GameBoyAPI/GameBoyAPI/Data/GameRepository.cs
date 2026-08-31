using GameBoyAPI.Entities;
using GameBoyAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameBoyAPI.Data
{
    public class GameRepository(AppDbContext context) : IGameRepository
    {
        public async Task<IEnumerable<Jatek>> GetAllAsync()
        {
            return await context.Jatekok.ToListAsync();
        }

        public async Task<Jatek?> GetByIdAsync(int id)
        {
            return await context.Jatekok.FindAsync(id);
        }

        public async Task<IEnumerable<Jatek>> GetByTypeAsync(string type)
        {
            return await context.Jatekok.Where(j => j.tipus_id.ToLower() == type.ToLower()).ToListAsync();
        }
    }
}
