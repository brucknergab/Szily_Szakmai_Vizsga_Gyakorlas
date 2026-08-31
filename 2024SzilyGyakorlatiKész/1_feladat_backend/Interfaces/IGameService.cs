using GameboyApi.DTOs;

namespace GameboyApi.Interfaces
{
    public interface IGameService
    {
        Task<IEnumerable<GameDto>> GetAllGamesAsync();
        Task<GameDto?> GetGameByIdAsync(int id);
        Task<IEnumerable<GameDto>> GetGamesByTypeAsync(string type);
    }
}