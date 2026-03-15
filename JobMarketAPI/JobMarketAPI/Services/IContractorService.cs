using JobMarketAPI.Models;

namespace JobMarketAPI.Services
{
    public interface IContractorService
    {
        Task<IEnumerable<Contractor>> GetContractorsAsync(string query);
    }
}
