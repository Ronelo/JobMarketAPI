using JobMarketAPI.Controllers;
using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using JobMarketAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using static JobMarketAPI.DTO.JobCreatDto;

public class JobControllerTests
{
    [Fact]
    public async Task Create_ValidJob_ReturnsCreated()
    {
        // Arrange
        var mockRepo = new Mock<IJobRepository>();
        var mockCustomerService = new Mock<ICustomerRepository>();
        var mockContractorService = new Mock<IContractorRepository>();

        mockRepo.Setup(r => r.AddAsync(It.IsAny<Job>()))
                .Returns(Task.CompletedTask);

        mockRepo.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

        var controller = new JobController(
            mockRepo.Object,
            mockCustomerService.Object,
            mockContractorService.Object);

        var dto = new JobDetailsDto
        {
            Description = "Junior Developer",
            Budget = 100000,
            StartDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(5),
            AcceptedBy = "Julia"
        };

        var result = await controller.Create(dto);

        var actionResult = Assert.IsType<CreatedAtActionResult>(result);

        var job = actionResult.Value as Job;
        Assert.NotNull(job);

        Assert.Equal("Junior Developer", job.Description);
    }

    [Fact]
    public async Task Update_JobNotFound_Returns404()
    {
        var mockRepo = new Mock<IJobRepository>();
        var mockCustomerService = new Mock<ICustomerRepository>();
        var mockContractorService = new Mock<IContractorRepository>();

        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Job?)null);

        var controller = new JobController(
            mockRepo.Object,
            mockCustomerService.Object,
            mockContractorService.Object);

        var dto = new JobDetailsDto
        {
            Description = "Update Job",
            Budget = 500,
            StartDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(1)
        };

        var result = await controller.Update(Guid.NewGuid(), dto);

        Assert.IsType<NotFoundResult>(result);
    }
}