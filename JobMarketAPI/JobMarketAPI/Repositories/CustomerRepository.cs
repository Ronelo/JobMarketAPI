using JobMarketAPI.Data;
using JobMarketAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace JobMarketAPI.Repositories
{
    public class CustomerRepository: ICustomerRepository
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public CustomerRepository(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IEnumerable<Customer>> SearchAsync(string query, int limit = 20)
        {
            // For GUID ID searches
            if (Guid.TryParse(query, out Guid id))
            {
                var customer = await _context.Customer.FindAsync(id);
                return customer != null ? new List<Customer> { customer } : Enumerable.Empty<Customer>();
            }

            // FirstName or LastName search
            return await _context.Customer
                .AsNoTracking()
                .Where(c => c.FirstName.StartsWith(query) || c.LastName.StartsWith(query))
                .OrderBy(c => c.LastName)
                .Take(limit)
                .ToListAsync();
        }
        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customer
                .AsNoTracking()
                .OrderBy(c => c.LastName)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            return await _context.Customer.FindAsync(id);
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customer.AddAsync(customer);
        }

        public async Task UpdateAsync(Customer customer)
        {
            _context.Customer.Update(customer);
        }

        public async Task DeleteAsync(Guid id)
        {
            var customer = await _context.Customer.FindAsync(id);
            if (customer != null)
                _context.Customer.Remove(customer);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Customer>> GetCustomersAsync(string query)
        {
            string cacheKey = $"search_{query.ToLower().Trim()}";

            // Try to get results from LRU Cache
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<Customer>? results))
            {
                // Cache miss: Fetch from SQL Server
                results = await SearchAsync(query);

                // Store in cache with an expiration (LRU behavior)
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5)) // Resets timer if accessed again
                    .SetSize(1); // Limits cache by entry count

                _cache.Set(cacheKey, results, cacheEntryOptions);
            }

            return results ?? Enumerable.Empty<Customer>();
        }
    }
}
