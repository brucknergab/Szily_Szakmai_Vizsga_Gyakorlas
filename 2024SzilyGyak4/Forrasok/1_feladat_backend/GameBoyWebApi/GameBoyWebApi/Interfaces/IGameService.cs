using GameBoyWebApi.DTOs;

namespace GameBoyWebApi.Interfaces
{
    public interface IGameService
    {
        Task<JatekDto?> GetByIdDTOAsync(int id);
        Task<IEnumerable<JatekDto>> GetAllDTOAsync();
        Task<IEnumerable<JatekDto>> GetByTypeDTOAsync(string tipus_id);


    }
}