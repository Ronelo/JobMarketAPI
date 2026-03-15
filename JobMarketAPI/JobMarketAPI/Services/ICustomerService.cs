using JobMarketAPI.Models;

namespace JobMarketAPI.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetCustomersAsync(string query);
    }
}
