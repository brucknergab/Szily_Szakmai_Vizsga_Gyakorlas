using GameBoyWebApi.Entities;

namespace GameBoyWebApi.Interfaces
{
    public interface IGameRepository
    {
        Task<Jatek?> GetByIdAsync(int id);
        Task<IEnumerable<Jatek>> GetAllAsync();
        Task<IEnumerable<Jatek>> GetByTypeAsync(string tipus_id);
    }
}