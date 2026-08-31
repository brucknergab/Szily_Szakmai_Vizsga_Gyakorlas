using GameBoyAPI.DTOs;
using GameBoyAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameBoyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController(IGameService gameService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JatekDTO>>> GetGames()
        {
            var games = await gameService.GetAllDtoAsync();
            if (!games.Any())
            {
                return NotFound("Nincs adat az adatbázisban (404)");
            }
            return Ok(games);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<JatekDTO>> GetId(int id)
        {
            var game = await gameService.GetDtoByIdAsync(id);
            if (game == null)
            {
                return NotFound($"Nincs {id} azonosítójú játék! (404) ");
            }
            return Ok(game);
        }


        [HttpGet("tipus_id/{tipus_id}")]
        public async Task<ActionResult<IEnumerable<JatekDTO>>> GetGamesByType(string tipus_id)
        {
            var games = await gameService.GetByTypeAsync(tipus_id);
            if (!games.Any()) return NotFound($"Egyetlen '{tipus_id}' kategóriájú játék sem található! (404)");

            return Ok(games);
        }

    }
}