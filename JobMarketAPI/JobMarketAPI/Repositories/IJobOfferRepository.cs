using JobMarketAPI.Models;

namespace JobMarketAPI.Repositories
{
    public interface IJobOfferRepository
    {
        Task<JobOffer?> GetByIdAsync(Guid id);
        Task<IEnumerable<JobOffer>> GetAllAsync();
        Task AddAsync(JobOffer offer);
        Task UpdateAsync(JobOffer offer);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}
