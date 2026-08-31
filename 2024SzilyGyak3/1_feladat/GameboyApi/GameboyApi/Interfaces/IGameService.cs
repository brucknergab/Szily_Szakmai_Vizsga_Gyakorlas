using GameboyApi.DTOs;

namespace GameboyApi.Interfaces
{
    public interface IGameService
    {

        Task<IEnumerable<JatekDto>> GetAllGamesDTOAsync();
        Task<IEnumerable<JatekDto>> GetAllTypeGamesDTOAsync(string tipus_id);
        Task<JatekDto> GetGameDTOById(int id);

    }
}