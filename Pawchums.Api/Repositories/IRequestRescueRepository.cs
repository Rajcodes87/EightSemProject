using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pawchums.Api.Models;

namespace Pawchums.Api.Repositories
{
    public interface IRequestRescueRepository
    {
        Task<IEnumerable<Requestrescue>> GetAllAsync();
        Task<Requestrescue> GetByIdAsync(Guid id);
        Task AddAsync(Requestrescue requestrescue);
        Task UpdateAsync(Requestrescue requestrescue);
        Task DeleteAsync(Guid id);
    }
}
