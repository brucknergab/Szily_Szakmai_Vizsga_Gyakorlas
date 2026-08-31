using AutoMapper;
using GameBoyAPI.DTOs;
using GameBoyAPI.Interfaces;

namespace GameBoyAPI.Services
{
    public class GameService(IGameRepository repo, IMapper mapper) : IGameService
    {
        public async Task<IEnumerable<JatekDTO>> GetAllDtoAsync()
        {
            var games = await repo.GetAllAsync();
            return mapper.Map<IEnumerable<JatekDTO>>(games);
        }

        public async Task<IEnumerable<JatekDTO>> GetByTypeAsync(string type)
        {
            var games = await repo.GetByTypeAsync(type);
            return mapper.Map<IEnumerable<JatekDTO>>(games);
        }

        public async Task<JatekDTO?> GetDtoByIdAsync(int id)
        {
            var game = await repo.GetByIdAsync(id);
            return mapper.Map<JatekDTO>(game); 
        }
    }
}