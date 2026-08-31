using AutoMapper;
using GameboyApi.DTOs;
using GameboyApi.Entities;

namespace GameboyApi.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Game, GameDto>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Name));
        }
    }
}