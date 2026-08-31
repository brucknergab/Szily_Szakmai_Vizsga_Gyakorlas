using AutoMapper;
using GameboyApi.DTOs;
using GameboyApi.Interfaces;

namespace GameboyApi.Services
{
    public class GameService(IGameRepository repo, IMapper mapper) : IGameService
    {
        public async Task<IEnumerable<JatekDto>> GetAllGamesDTOAsync()
        {
            var games = await repo.GetAllGamesAsync();
            return mapper.Map<IEnumerable<JatekDto>>(games);
        }

        public async Task<IEnumerable<JatekDto>> GetAllTypeGamesDTOAsync(string tipus_id)
        {
            var games = await repo.GetAllTypeGamesAsync(tipus_id);
            return mapper.Map<IEnumerable<JatekDto>>(games);
        }

        public async Task<JatekDto> GetGameDTOById(int id)
        {
            var game = await repo.GetGameById(id);
            return mapper.Map<JatekDto>(game);
        }
    }
}