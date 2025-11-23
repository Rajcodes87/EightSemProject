using Pawchums.Models;

namespace Pawchums.Repositories;
    public interface IRequestRescueRepository
    {
    Task<IEnumerable<Requestrescue>> GetAllAsync();
    Task<Requestrescue> GetByIdAsync(Guid id);
    Task AddAsync(Requestrescue requestrescue);
    Task UpdateAsync(Requestrescue requestrescue);
    Task DeleteAsync(Guid id);
    Task <IEnumerable<Requestrescue>> GetAllSortedByTitleAsync();
    Task<Requestrescue> SearchByTitleAsync(string title);

}
