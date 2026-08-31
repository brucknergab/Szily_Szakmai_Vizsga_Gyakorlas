using AutoMapper;
using GameboyApi.Dtos;
using GameboyApi.Entities;

namespace GameboyApi.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Game, GameDto>();
        }
    }
}
