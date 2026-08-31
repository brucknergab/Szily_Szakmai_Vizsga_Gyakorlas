using AutoMapper;
using GameBoyWebApi.DTOs;
using GameBoyWebApi.Entities;
using GameBoyWebApi.Interfaces;

namespace GameBoyWebApi.Services
{
    public class GameServices(IGameRepository repo, IMapper mapper) : IGameService
    {
        public async Task<IEnumerable<JatekDto>> GetAllDTOAsync()
        {
            var games = await repo.GetAllAsync();
            return mapper.Map<IEnumerable<JatekDto>>(games);
        }

        public async Task<JatekDto?> GetByIdDTOAsync(int id)
        {
            var game = await repo.GetByIdAsync(id);
            return mapper.Map<JatekDto>(game);
        }

        public async Task<IEnumerable<JatekDto>> GetByTypeDTOAsync(string tipus_id)
        {
            var games = await repo.GetByTypeAsync(tipus_id);
            return mapper.Map<IEnumerable<JatekDto>>(games);
        }
    }
}
