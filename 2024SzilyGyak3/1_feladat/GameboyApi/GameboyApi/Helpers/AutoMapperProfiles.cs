using AutoMapper;
using GameboyApi.DTOs;
using GameboyApi.Enitites;

namespace GameboyApi.Helpers
{
    public class AutoMapperProfiles : Profile
    {

        public AutoMapperProfiles()
        {
            CreateMap<Jatek, JatekDto>();
            CreateMap<JatekDto, Jatek>();//Ez akkor kell csak, ha akarunk új adatot felvenni a db-be.
        }

    }
}