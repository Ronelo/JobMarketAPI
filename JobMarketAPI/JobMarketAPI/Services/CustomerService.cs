using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using JobMarketAPI.Services;
using Microsoft.Extensions.Caching.Memory;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;
    private readonly IMemoryCache _cache;

    public CustomerService(ICustomerRepository repo, IMemoryCache cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task<IEnumerable<Customer>> GetCustomersAsync(string query)
    {
        string cacheKey = $"search_{query.ToLower().Trim()}";

        // Try to get results from LRU Cache
        if (!_cache.TryGetValue(cacheKey, out IEnumerable<Customer>? results))
        {
            // Cache miss: Fetch from SQL Server
            results = await _repo.SearchAsync(query);

            // Store in cache with an expiration (LRU behavior)
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5)) // Resets timer if accessed again
                .SetSize(1); // Limits cache by entry count

            _cache.Set(cacheKey, results, cacheEntryOptions);
        }

        return results ?? Enumerable.Empty<Customer>();
    }
}