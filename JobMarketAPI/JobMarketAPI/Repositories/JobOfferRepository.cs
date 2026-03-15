using JobMarketAPI.Data;
using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using Microsoft.EntityFrameworkCore;

public class JobOfferRepository : IJobOfferRepository
{
    private readonly AppDbContext _context;

    public JobOfferRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<JobOffer>> GetAllAsync()
    {
        return await _context.JobOffer
            .AsNoTracking()
            .OrderByDescending(j => j.Price)
            .ToListAsync();
    }

    public async Task<JobOffer?> GetByIdAsync(Guid id)
    {
        return await _context.JobOffer.FindAsync(id);
    }

    public async Task AddAsync(JobOffer offer)
    {
        await _context.JobOffer.AddAsync(offer);
    }

    public async Task UpdateAsync(JobOffer offer)
    {
        _context.JobOffer.Update(offer);
    }

    public async Task DeleteAsync(Guid id)
    {
        var offer = await _context.JobOffer.FindAsync(id);
        if (offer != null)
            _context.JobOffer.Remove(offer);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}