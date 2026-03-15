using JobMarketAPI.Data;
using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using JobMarketAPI.Tests.Helpers;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Xunit;

public class JobRepositoryTests
{
    [Fact]
    public async Task AddAsync_ShouldSaveJob()
    {
        // Arrange
        var context = DbContextFactory.Create();
        var repo = new JobRepository(context);

        var job = new Job
        {
            Id = Guid.NewGuid(),
            Description = "Backend Developer",
            Budget = 5000,
            AcceptedBy = "HR"
        };

        // Act
        await repo.AddAsync(job);
        await repo.SaveChangesAsync();

        // Assert
        var result = await context.Job.FirstOrDefaultAsync();

        Assert.NotNull(result);
        Assert.Equal("Backend Developer", result.Description);
    }
}