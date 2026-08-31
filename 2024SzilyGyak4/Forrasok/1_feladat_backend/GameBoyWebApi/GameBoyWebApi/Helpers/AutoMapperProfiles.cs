using AutoMapper;
using GameBoyWebApi.DTOs;
using GameBoyWebApi.Entities;

namespace GameBoyWebApi.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Jatek, JatekDto>();
            CreateMap<JatekDto, JatekDto>();
        }
    }
}