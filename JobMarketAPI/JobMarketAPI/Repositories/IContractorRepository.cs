using JobMarketAPI.Models;

namespace JobMarketAPI.Repositories
{
    public interface IContractorRepository
    {
        Task<IEnumerable<Contractor>> SearchAsync(string query);
        Task<IEnumerable<Contractor>> GetAllAsync();
        Task<Contractor?> GetByIdAsync(Guid id);
        Task AddAsync(Contractor contractor);
        Task UpdateAsync(Contractor contractor);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
        Task<IEnumerable<Contractor>> GetContractorsAsync(string query);
    }
}
