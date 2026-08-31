using GameboyApi.DTOs;
using GameboyApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameboyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController(IGameService gameService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GameDto>>> GetGames()
        {
            var games = await gameService.GetAllGamesAsync();
            if (!games.Any()) return NotFound("Nincs adat az adatbázisban. (404)");
            
            return Ok(games);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GameDto>> GetGame(int id)
        {
            var game = await gameService.GetGameByIdAsync(id);
            if (game == null) return NotFound($"Nincs {id} azonosítójú játék! (404)");
            
            return Ok(game);
        }

        [HttpGet("tipus_id/{tipus_id}")]
        public async Task<ActionResult<IEnumerable<GameDto>>> GetGamesByType(string tipus_id)
        {
            var games = await gameService.GetGamesByTypeAsync(tipus_id);
            if (!games.Any()) return NotFound($"Egyetlen '{tipus_id}' kategóriájú játék sem található! (404)");
            
            return Ok(games);
        }
    }
}
