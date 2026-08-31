using GameBoyAPI.DTOs;

namespace GameBoyAPI.Interfaces
{
    public interface IGameService
    {
        Task<JatekDTO?> GetDtoByIdAsync(int id);
        Task<IEnumerable<JatekDTO>> GetAllDtoAsync();
        Task<IEnumerable<JatekDTO>> GetByTypeAsync(string type);

    }
}