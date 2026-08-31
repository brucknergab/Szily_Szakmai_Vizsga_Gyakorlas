using GameboyApi.Enitites;
using GameboyApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameboyApi.Data
{
    public class GameRepository(AppDbContext context) : IGameRepository
    {
        public async Task<IEnumerable<Jatek>> GetAllGamesAsync()
        {
            return await context.Jatekok.ToListAsync();
        }

        public async Task<IEnumerable<Jatek>> GetAllTypeGamesAsync(string tipus_id)
        {
            return await context.Jatekok.Where(j => j.Tipus_id == tipus_id).ToListAsync();
        }

        public async Task<Jatek> GetGameById(int id)
        {
            return await context.Jatekok.FindAsync(id);
        }
    }
}