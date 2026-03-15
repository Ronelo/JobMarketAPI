using JobMarketAPI.Models;

namespace JobMarketAPI.Repositories
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> SearchAsync(string query, int limit = 20);
        Task<Customer?> GetByIdAsync(Guid id);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
        Task<IEnumerable<Customer>> GetCustomersAsync(string query);
    }
}
