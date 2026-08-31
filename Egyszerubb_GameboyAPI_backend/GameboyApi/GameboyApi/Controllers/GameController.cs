using GameboyApi.Dtos;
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

            return Ok(games); // 200 JSOn válasz
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GameDto>> GetGame(int id)
        {
            var game = await gameService.GetGameByIdAsync(id);
            if (game == null) return NotFound($"Nincs {id} azonosítójú játék! (404)");

            return Ok(game);
        }

        [HttpGet("type/{type}")]
        public async Task<ActionResult<IEnumerable<GameDto>>> GetGamesByType(string type)
        {
            var games = await gameService.GetGamesByTypeAsync(type);
            if (!games.Any()) return NotFound($"Egyetlen '{type}' kategóriájú játék sem található! (404)");

            return Ok(games);
        }
    }
}