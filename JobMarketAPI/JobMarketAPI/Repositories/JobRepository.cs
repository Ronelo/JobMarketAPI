using JobMarketAPI.Data;
using JobMarketAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobMarketAPI.Repositories
{
    public class JobRepository : IJobRepository
    {
        private readonly AppDbContext _context;

        public JobRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Job>> GetAllAsync()
        {
            return await _context.Job
                .AsNoTracking()
                .OrderByDescending(j => j.StartDate)
                .ToListAsync();
        }
        public async Task<Job?> GetByIdAsync(Guid id) =>
            await _context.Job.AsNoTracking().FirstOrDefaultAsync(j => j.Id == id);

        public async Task AddAsync(Job job) =>
            await _context.Job.AddAsync(job);

        public async Task UpdateAsync(Job job)
        {
            _context.Job.Update(job);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Guid id)
        {
            var job = await _context.Job.FindAsync(id);
            if (job != null) _context.Job.Remove(job);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}