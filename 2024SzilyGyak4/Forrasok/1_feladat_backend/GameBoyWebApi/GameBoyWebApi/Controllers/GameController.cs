using GameBoyWebApi.DTOs;
using GameBoyWebApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameBoyWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController(IGameService gameService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JatekDto>>> GetAllGames()
        {
            var games = await gameService.GetAllDTOAsync();
            if (!games.Any())
            {
                return NotFound("Nincs adat az adatbázisban! 404");
            }
            return Ok(games);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<JatekDto>> GetGameById(int id)
        {
            var game = await gameService.GetByIdDTOAsync(id);
            if (game == null)
            {
                return NotFound($"Nem található ilyen Id-val rendelkező rekord: {id}");
            }
            return Ok(game);
        }

        [HttpGet("tipus_id/{tipus_id}")]
        public async Task<ActionResult<IEnumerable<JatekDto>>> GetGamesByType(string tipus_id)
        {
            var games = await gameService.GetByTypeDTOAsync(tipus_id);
            if (games.Any())
            {
                return NotFound($"Nincs ilyen típusú játék az adatbázisban: {tipus_id}");
            }
            return Ok(games);
        }



    }
}