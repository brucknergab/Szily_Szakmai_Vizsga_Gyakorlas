using AutoMapper;
using GameboyApi.DTOs;
using GameboyApi.Interfaces;

namespace GameboyApi.Services
{
    public class GameService(IGameRepository repo, IMapper mapper) : IGameService
    {
        public async Task<IEnumerable<GameDto>> GetAllGamesAsync()
        {
            var games = await repo.GetAllAsync();
            return mapper.Map<IEnumerable<GameDto>>(games);
        }

        public async Task<GameDto?> GetGameByIdAsync(int id)
        {
            var game = await repo.GetByIdAsync(id);
            if (game == null) return null;
            return mapper.Map<GameDto>(game);
        }

        public async Task<IEnumerable<GameDto>> GetGamesByTypeAsync(string type)
        {
            var games = await repo.GetByTypeAsync(type);
            return mapper.Map<IEnumerable<GameDto>>(games);
        }
    }
}
