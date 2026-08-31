using GameBoyAPI.Entities;

namespace GameBoyAPI.Interfaces
{
    public interface IGameRepository
    {

        Task<Jatek?> GetByIdAsync(int id);
        Task<IEnumerable<Jatek>> GetAllAsync();
        Task<IEnumerable<Jatek>> GetByTypeAsync(string type);

    }
}