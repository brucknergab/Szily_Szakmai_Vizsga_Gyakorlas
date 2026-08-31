using AutoMapper;
using GameBoyAPI.DTOs;
using GameBoyAPI.Entities;

namespace GameBoyAPI.Helpers
{
    public class AutomapperProfiles : Profile
    {

        public AutomapperProfiles()
        {
            CreateMap<Jatek, JatekDTO>();
            CreateMap<JatekDTO, Jatek>();
        }

    }
}