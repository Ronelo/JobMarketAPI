using JobMarketAPI.Repositories;
using JobMarketAPI.Models;
using Xunit;
using JobMarketAPI.Tests.Helpers;

public class JobOfferRepoTests
{
    [Fact]
    public async Task AddJobOffer_ShouldSaveToDb()
    {
        var context = DbContextFactory.Create();
        var repo = new JobOfferRepository(context);

        var offer = new JobOffer
        {
            Id = Guid.NewGuid(),
            JobId = Guid.NewGuid(),
            ContractorId = 1,
            Price = 1000m
        };

        await repo.AddAsync(offer);
        await repo.SaveChangesAsync();

        var result = await repo.GetByIdAsync(offer.Id);
        Assert.NotNull(result);
        Assert.Equal(1000m, result!.Price);
    }
}