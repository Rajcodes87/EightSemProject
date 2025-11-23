using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Pawchums.Api.Models;

namespace Pawchums.Api.Repositories
{
    public class RequestRescueRepository : IRequestRescueRepository
    {
        private readonly RequestRescueDbContext _context;

        public RequestRescueRepository(RequestRescueDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Requestrescue>> GetAllAsync()
        {
            return await _context.Requestrescue.ToListAsync();
        }

        public async Task<Requestrescue> GetByIdAsync(Guid id)
        {
            var result = await _context.Requestrescue.FindAsync(id);
            if (result == null)
            {
                throw new Exception("Requestrescue not found");
            }
            return result;
        }

        public async Task AddAsync(Requestrescue requestrescue)
        {
            await _context.Requestrescue.AddAsync(requestrescue);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Requestrescue requestrescue)
        {
            _context.Requestrescue.Update(requestrescue);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var requestrescue = await _context.Requestrescue.FindAsync(id);
            if (requestrescue == null)
            {
                throw new Exception("Requestrescue not found");
            }
            _context.Requestrescue.Remove(requestrescue);
            await _context.SaveChangesAsync();
        }
    }
}
