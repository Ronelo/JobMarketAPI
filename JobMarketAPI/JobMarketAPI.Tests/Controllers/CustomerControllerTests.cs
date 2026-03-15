using JobMarketAPI.Controllers;
using JobMarketAPI.DTO;
using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using static JobMarketAPI.DTO.CustomerDto;

public class CustomerControllerTests
{
    [Fact]
    public async Task Create_CustomerActionTest()
    {
        var mockRepo = new Mock<ICustomerRepository>();
        mockRepo.Setup(r => r.AddAsync(It.IsAny<Customer>())).Returns(Task.CompletedTask);
        mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var controller = new CustomerController(mockRepo.Object);

        var dto = new CustomerDetailsDto
        {
            FirstName = "Test",
            LastName = "User"
        };

        var result = await controller.Create(dto);
        var actionResult = Assert.IsType<CreatedAtActionResult>(result);
        var customer = Assert.IsType<Customer>(actionResult.Value!);
        Assert.Equal("Test", customer.FirstName);
    }

    [Fact]
    public async Task GetById_NotFound_ShouldReturn404()
    {
        var mockRepo = new Mock<ICustomerRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Customer?)null);

        var controller = new CustomerController(mockRepo.Object);
        var result = await controller.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }
}