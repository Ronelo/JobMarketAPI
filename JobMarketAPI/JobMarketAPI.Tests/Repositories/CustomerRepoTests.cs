using JobMarketAPI.Repositories;
using JobMarketAPI.Models;
using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using JobMarketAPI.Controllers;
using static JobMarketAPI.DTO.CustomerDto;

public class CustomerRepoTests
{
    [Fact]
    public async Task Create_ShouldAddCustomer()
    {
        // Arrange
        var mockRepo = new Mock<ICustomerRepository>();

        mockRepo.Setup(r => r.AddAsync(It.IsAny<Customer>()))
                .Returns(Task.CompletedTask);

        mockRepo.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

        var controller = new CustomerController(mockRepo.Object);

        var dto = new CustomerDetailsDto
        {
            FirstName = "Charlie",
            LastName = "Brown"
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        var actionResult = Assert.IsType<CreatedAtActionResult>(result);
        var customer = Assert.IsType<Customer>(actionResult.Value);

        Assert.Equal("Charlie", customer.FirstName);
    }

    [Fact]
    public async Task GetAll_ShouldReturnCustomers()
    {
        // Arrange
        var mockRepo = new Mock<ICustomerRepository>();

        var customers = new List<Customer>
        {
            new Customer { Id = Guid.NewGuid(), FirstName = "Alice", LastName = "Smith" },
            new Customer { Id = Guid.NewGuid(), FirstName = "Bob", LastName = "Jones" }
        };

        mockRepo.Setup(r => r.GetAllAsync())
                .ReturnsAsync(customers);

        var controller = new CustomerController(mockRepo.Object);

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedCustomers = Assert.IsType<List<Customer>>(okResult.Value);

        Assert.Equal(2, returnedCustomers.Count());
    }

    [Fact]
    public async Task Delete_ShouldReturnNoContent()
    {
        // Arrange
        var mockRepo = new Mock<ICustomerRepository>();

        var customerId = Guid.NewGuid();

        mockRepo.Setup(r => r.GetByIdAsync(customerId))
                .ReturnsAsync(new Customer { Id = customerId });

        mockRepo.Setup(r => r.DeleteAsync(customerId))
                .Returns(Task.CompletedTask);

        mockRepo.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

        var controller = new CustomerController(mockRepo.Object);

        // Act
        var result = await controller.Delete(customerId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }
}