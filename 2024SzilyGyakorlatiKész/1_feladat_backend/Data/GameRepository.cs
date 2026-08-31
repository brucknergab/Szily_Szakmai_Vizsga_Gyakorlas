using GameboyApi.Entities;
using GameboyApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameboyApi.Data
{
    public class GameRepository(AppDbContext context) : IGameRepository
    {
        public async Task<IEnumerable<Game>> GetAllAsync()
        {
            return await context.Games.ToListAsync();
        }

        public async Task<Game?> GetByIdAsync(int id)
        {
            return await context.Games.FindAsync(id);
        }

        public async Task<IEnumerable<Game>> GetByTypeAsync(string type)
        {
            return await context.Games
                .Where(g => g.Type.ToLower() == type.ToLower())
                .ToListAsync();
        }
    }
}
