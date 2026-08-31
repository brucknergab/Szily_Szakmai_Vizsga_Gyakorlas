using Microsoft.AspNetCore.Mvc;
using Tabletek_WebApi.DTOs;
using Tabletek_WebApi.Interfaces;

namespace Tabletek_WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TabletController(ITabletService tabletService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TabletDto>>> GetAllTabletsContAsync()
        {
            var tablets = await tabletService.GetAllDto();

            if (!tablets.Any())
            {
                return NotFound("Nincs adat az adatbázisban! 404");
            }

            return Ok(tablets);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<TabletDto>> GetByIdContAsync(int id)
        {
            var tablet = await tabletService.GetByIdDto(id);

            if (tablet == null)
            {
                return NotFound($"Nem található ilyen id-val rendelkező rekord: {id}");
            }
            return Ok(tablet);
        }

        [HttpGet("gyarto/{gyarto}")]
        public async Task<ActionResult<TabletDto>> GetAllByGyartoContAsync(string gyarto)
        {
            var tablets = await tabletService.GetTypeDto(gyarto);

            if (!tablets.Any())
            {
                return NotFound($"Nem található ilyen gyártóval rendelkező rekord: {gyarto}");
            }
            return Ok(tablets);
        }

    }
}