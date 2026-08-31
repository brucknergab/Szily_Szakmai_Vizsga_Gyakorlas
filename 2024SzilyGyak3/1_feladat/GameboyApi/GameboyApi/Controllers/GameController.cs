using GameboyApi.DTOs;
using GameboyApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameboyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController(IGameService gameService) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<JatekDto>> GetGames()
        {
            var games = await gameService.GetAllGamesDTOAsync();
            if (games == null) { return NotFound("Nincs az adatbázisban elérhető rekord."); }
            return Ok(games);
        }


        [HttpGet("Tipus_id")]
        public async Task<ActionResult<JatekDto>> GetGamesByType(string tipus_id)
        {
            var games = await gameService.GetAllTypeGamesDTOAsync(tipus_id);
            if (games == null) { return NotFound($"Nincs ilyen típusú rekord az adatbázisban: {tipus_id}"); }
            return Ok(games);
        }


        [HttpGet("id")]
        public async Task<ActionResult<JatekDto>> GetGameById(int id)
        {
            var game = await gameService.GetGameDTOById(id);
            if (game == null) { return NotFound($"Nem található ilyen id-val rendelkező játék az adatbázisban: {id}"); }
            return Ok(game);
        }
    }
}