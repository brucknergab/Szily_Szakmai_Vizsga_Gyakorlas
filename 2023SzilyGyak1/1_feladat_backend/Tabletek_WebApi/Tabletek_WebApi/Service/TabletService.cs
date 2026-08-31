using AutoMapper;
using Tabletek_WebApi.Data;
using Tabletek_WebApi.DTOs;
using Tabletek_WebApi.Interfaces;

namespace Tabletek_WebApi.Service
{
    public class TabletService(ITabletRepository repo, IMapper mapper) : ITabletService
    {
        public async Task<IEnumerable<TabletDto>> GetAllDto()
        {
            var tablets = await repo.GetAllRepo();
            return mapper.Map<IEnumerable<TabletDto>>(tablets);
        }

        public async Task<TabletDto?> GetByIdDto(int id)
        {
            var tablet = await repo.GetByIdRepo(id);
            return mapper.Map<TabletDto>(tablet);
        }

        public async Task<IEnumerable<TabletDto>> GetTypeDto(string gyarto)
        {
            var tablets = await repo.GetTypeRepo(gyarto);
            return mapper.Map<IEnumerable<TabletDto>>(tablets);
        }
    }
}