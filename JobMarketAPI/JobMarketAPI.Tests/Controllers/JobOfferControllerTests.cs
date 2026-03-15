using JobMarketAPI.Controllers;
using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using static JobMarketAPI.DTO.JobOfferDto;

public class JobOfferControllerTests
{
    [Fact]
    public async Task Create_ValidJobOffer_ReturnsCreated()
    {
        var mockRepo = new Mock<IJobOfferRepository>();

        mockRepo.Setup(r => r.AddAsync(It.IsAny<JobOffer>()))
                .Returns(Task.CompletedTask);

        mockRepo.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

        var controller = new JobOfferController(mockRepo.Object);

        var dto = new JobOfferCreateDto
        {
            JobId = Guid.NewGuid(),
            ContractorId = 1,
            Price = 500
        };

        var result = await controller.Create(dto);

        var actionResult = Assert.IsType<CreatedAtActionResult>(result);
        var offer = Assert.IsAssignableFrom<JobOffer>(actionResult.Value);

        Assert.Equal(500, offer.Price);

        mockRepo.Verify(r => r.AddAsync(It.IsAny<JobOffer>()), Times.Once);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        var mockRepo = new Mock<IJobOfferRepository>();

        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((JobOffer?)null);

        var controller = new JobOfferController(mockRepo.Object);

        var result = await controller.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }
}