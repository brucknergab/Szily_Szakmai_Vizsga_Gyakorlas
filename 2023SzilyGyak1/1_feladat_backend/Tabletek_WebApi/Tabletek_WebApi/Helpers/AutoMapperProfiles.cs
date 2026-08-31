using AutoMapper;
using Tabletek_WebApi.Entities;
using Tabletek_WebApi.DTOs;

namespace Tabletek_WebApi.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Tablet, TabletDto>();
            CreateMap<TabletDto, TabletDto>();
        }

    }
}