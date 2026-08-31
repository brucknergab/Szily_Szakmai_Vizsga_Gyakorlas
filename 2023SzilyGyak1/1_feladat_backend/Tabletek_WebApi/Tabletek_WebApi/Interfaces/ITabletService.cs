using Tabletek_WebApi.DTOs;

namespace Tabletek_WebApi.Interfaces
{
    public interface ITabletService
    {
        Task<TabletDto?> GetByIdDto(int id);
        Task<IEnumerable<TabletDto>> GetAllDto();
        Task<IEnumerable<TabletDto>> GetTypeDto(string gyarto);
    }
}