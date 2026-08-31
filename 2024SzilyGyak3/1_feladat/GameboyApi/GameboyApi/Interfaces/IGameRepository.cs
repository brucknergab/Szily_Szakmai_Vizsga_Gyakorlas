using GameboyApi.Enitites;
namespace GameboyApi.Interfaces
{
    public interface IGameRepository
    {
        Task<IEnumerable<Jatek>> GetAllGamesAsync();
        Task<IEnumerable<Jatek>> GetAllTypeGamesAsync(string tipus_id);
        Task<Jatek> GetGameById(int id);

    }
}