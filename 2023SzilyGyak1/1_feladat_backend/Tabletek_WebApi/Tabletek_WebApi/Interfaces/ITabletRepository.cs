using Tabletek_WebApi.Entities;

namespace Tabletek_WebApi.Interfaces
{
    public interface ITabletRepository
    {
        Task<Tablet?> GetByIdRepo(int id);
        Task<IEnumerable<Tablet>> GetAllRepo();
        Task<IEnumerable<Tablet>> GetTypeRepo(string gyarto);

    }
}