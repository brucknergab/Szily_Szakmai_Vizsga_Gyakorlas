using GameboyApi.Entities;

namespace GameboyApi.Interfaces
{
    public interface IGameRepository
    {
        Task<IEnumerable<Game>> GetAllAsync();
        Task<Game?> GetByIdAsync(int id);
        Task<IEnumerable<Game>> GetByTypeAsync(string type);
    }
}
