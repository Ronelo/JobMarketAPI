using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace JobMarketAPI.Services
{
    public class ContractorService: IContractorService
    {
        private readonly IContractorRepository _contractorRepository;
        private readonly IMemoryCache _cache;

        public ContractorService(IContractorRepository repo, IMemoryCache cache)
        {
           _contractorRepository = repo;
            _cache = cache;
        }

        public async Task<IEnumerable<Contractor>> GetContractorsAsync(string query)
        {
            string cacheKey = $"contractor_search_{query.ToLower().Trim()}";

            if (!_cache.TryGetValue(cacheKey, out IEnumerable<Contractor>? results))
            {
                results = await _contractorRepository.SearchAsync(query);

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSize(1)
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10));

                _cache.Set(cacheKey, results, cacheOptions);
            }

            return results ?? Enumerable.Empty<Contractor>();
        }
    }
}
