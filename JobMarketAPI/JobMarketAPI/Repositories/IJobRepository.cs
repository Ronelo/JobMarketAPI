using JobMarketAPI.Models;

namespace JobMarketAPI.Repositories
{
    public interface IJobRepository
    {
        Task<IEnumerable<Job>> GetAllAsync();
        Task<Job?> GetByIdAsync(Guid id);
        Task AddAsync(Job job);
        Task UpdateAsync(Job job);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}
