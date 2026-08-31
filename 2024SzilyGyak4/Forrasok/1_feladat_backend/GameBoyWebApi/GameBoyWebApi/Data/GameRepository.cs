using GameBoyWebApi.Entities;
using GameBoyWebApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameBoyWebApi.Data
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

        public async Task<IEnumerable<Jatek>> GetByTypeAsync(string tipus_id)
        {
            return await context.Jatekok.Where(j => j.Tipus_id == tipus_id).ToListAsync();
        }
    }
}