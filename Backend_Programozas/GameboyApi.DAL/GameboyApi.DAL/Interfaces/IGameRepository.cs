using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using GameboyApi.DAL.Entities;

namespace GameboyApi.DAL.Interfaces
{
    public interface IGameRepository
    {

        Task<IEnumerable<Game>> GetAllAsync();

        Task<Game?> GetByIdAsync(int id);

        Task<IEnumerable<Game>> GetByTypeAsync(string type);

    }
}