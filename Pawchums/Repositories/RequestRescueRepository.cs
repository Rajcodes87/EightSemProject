using Pawchums.Data;
using Pawchums.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
namespace Pawchums.Repositories;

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
        if(requestrescue == null)
        {
            throw new Exception("Requestrescue not found");
        }
        _context.Requestrescue.Remove(requestrescue);
        await _context.SaveChangesAsync();
    }
    public async Task<IEnumerable<Requestrescue>> GetAllSortedByTitleAsync()
    {
        return await _context.Requestrescue.OrderBy(r => r.Title).ToListAsync();
    }
    //Algorithm implementation of binary search
    public async Task<Requestrescue> SearchByTitleAsync(string title)
    {
        var sortedRescues = await GetAllSortedByTitleAsync();
        return BinarySearchByTitle(sortedRescues.ToList(), title);
    }

    private Requestrescue BinarySearchByTitle(List<Requestrescue> rescues, string title)
    {
        int left = 0;
        int right = rescues.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            int comparison = string.Compare(rescues[mid].Title, title, StringComparison.OrdinalIgnoreCase);

            if (comparison == 0)
            {
                return rescues[mid];
            }
            if (comparison < 0)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return null;
    }


}

