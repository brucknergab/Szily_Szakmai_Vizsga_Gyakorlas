using GameboyApi.DAL.Data;
using GameboyApi.DAL.Entities;
using GameboyApi.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameboyApi.DAL.Repositories
{
    internal class GameRepository : IGameRepository
    {

        private readonly AppDbContext _context;

        public GameRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Game>> GetAllAsync()
        {
            return await _context.Games.ToListAsync();
        }

        public Task<Game?> GetByIdAsync(int id)
        {
            return _context.Games.Where(g => g.Id == id).FirstOrDefaultAsync();
        }

        public Task<IEnumerable<Game>> GetByTypeAsync(string type)
        {
            return _context.Games.Where(g => g.Type == type).ToListAsync();
        }
    }
}
