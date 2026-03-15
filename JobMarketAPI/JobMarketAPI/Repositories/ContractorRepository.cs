using JobMarketAPI.Data;
using JobMarketAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace JobMarketAPI.Repositories
{
    public class ContractorRepository : IContractorRepository
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public ContractorRepository(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IEnumerable<Contractor>> SearchAsync(string query)
        {
            // 1. Check if the query is an ID (Direct Lookup)
            if (int.TryParse(query, out int id))
            {
                var contractor = await _context.Contractor.FindAsync(id);
                return contractor != null ? new[] { contractor } : Enumerable.Empty<Contractor>();
            }

            // 2. Search by Business Name (Utilizes B-Tree Index on Name)
            return await _context.Contractor
                .AsNoTracking()
                .Where(c => c.Name.Contains(query)) // Or .StartsWith() for better index usage
                .OrderByDescending(c => c.Rating)   // Sort by rating for better UX
                .Take(20)                          // Pagination limit
                .ToListAsync();
        }
        public async Task<IEnumerable<Contractor>> GetAllAsync()
        {
            return await _context.Contractor.ToListAsync();
        }

        public async Task<Contractor?> GetByIdAsync(Guid id)
        {
            return await _context.Contractor.FindAsync(id);
        }

        public async Task AddAsync(Contractor contractor)
        {
            await _context.Contractor.AddAsync(contractor);
        }

        public async Task UpdateAsync(Contractor contractor)
        {
            _context.Contractor.Update(contractor);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Guid id)
        {
            var contractor = await _context.Contractor.FindAsync(id);
            if (contractor != null)
            {
                _context.Contractor.Remove(contractor);
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Contractor>> GetContractorsAsync(string query)
        {
            string cacheKey = $"contractor_search_{query.ToLower().Trim()}";

            if (!_cache.TryGetValue(cacheKey, out IEnumerable<Contractor>? results))
            {
                results = await SearchAsync(query);

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSize(1)
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10));

                _cache.Set(cacheKey, results, cacheOptions);
            }

            return results ?? Enumerable.Empty<Contractor>();
        }
    }
}
