using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;
using CrudTest.Application.Services;
using FluentAssertions;
using Moq;

namespace CrudTest.Application.UnitTests;

// Pure unit tests: repository is mocked, no database involved.
public sealed class CustomerServiceTests
{
    [Fact]
    public async Task GetPagedAsync_ShouldMapAndReturnPagedResult()
    {
        var repositoryMock = new Mock<ICustomerRepository>();
        repositoryMock
            .Setup(x => x.GetPagedCustomersAsync(1, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                new List<CustomerReadModel>
                {
                    new() { CustomerId = 1, Email = "alice@example.com", FullName = "Alice Rossi" },
                    new() { CustomerId = 2, Email = "bob@example.com",   FullName = "Bob Bianchi" }
                } as IReadOnlyList<CustomerReadModel>,
                2));

        var service = new CustomerService(repositoryMock.Object);

        var result = await service.GetPagedAsync(1, 2);

        result.Items.Should().HaveCount(2);
        result.Items[0].Email.Should().Be("alice@example.com");
        result.TotalItems.Should().Be(2);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCustomerExists_ShouldReturnDto()
    {
        var repositoryMock = new Mock<ICustomerRepository>();
        repositoryMock
            .Setup(x => x.GetCustomerByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CustomerReadModel { CustomerId = 1, Email = "alice@example.com", FullName = "Alice Rossi" });

        var service = new CustomerService(repositoryMock.Object);

        var result = await service.GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.FullName.Should().Be("Alice Rossi");
    }

    [Fact]
    public async Task GetByIdAsync_WhenCustomerNotFound_ShouldReturnNull()
    {
        // This verifies the service correctly propagates a "not found" result from the repository.
        var repositoryMock = new Mock<ICustomerRepository>();
        repositoryMock
            .Setup(x => x.GetCustomerByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerReadModel?)null);

        var service = new CustomerService(repositoryMock.Object);

        var result = await service.GetByIdAsync(99);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldCallRepositoryAndReturnCustomerId()
    {
        var repositoryMock = new Mock<ICustomerRepository>();
        repositoryMock
            .Setup(x => x.CreateCustomerAsync("newcustomer@example.com", "New Customer", It.IsAny<CancellationToken>()))
            .ReturnsAsync(42);

        var service = new CustomerService(repositoryMock.Object);

        var result = await service.CreateAsync(new CreateCustomerDto { Email = "newcustomer@example.com", FullName = "New Customer" });

        result.Should().Be(42);
        repositoryMock.Verify(x => x.CreateCustomerAsync("newcustomer@example.com", "New Customer", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenSuccessful_ShouldReturnTrue()
    {
        var repositoryMock = new Mock<ICustomerRepository>();
        repositoryMock
            .Setup(x => x.UpdateCustomerAsync(1, "updated@example.com", "Updated Name", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new CustomerService(repositoryMock.Object);

        var result = await service.UpdateAsync(new UpdateCustomerDto { CustomerId = 1, Email = "updated@example.com", FullName = "Updated Name" });

        result.Should().BeTrue();
        repositoryMock.Verify(x => x.UpdateCustomerAsync(1, "updated@example.com", "Updated Name", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenCustomerNotFound_ShouldReturnFalse()
    {
        var repositoryMock = new Mock<ICustomerRepository>();
        repositoryMock
            .Setup(x => x.UpdateCustomerAsync(99, "email@example.com", "Name", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new CustomerService(repositoryMock.Object);

        var result = await service.UpdateAsync(new UpdateCustomerDto { CustomerId = 99, Email = "email@example.com", FullName = "Name" });

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_WhenSuccessful_ShouldReturnTrue()
    {
        var repositoryMock = new Mock<ICustomerRepository>();
        repositoryMock
            .Setup(x => x.DeleteCustomerAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new CustomerService(repositoryMock.Object);

        var result = await service.DeleteAsync(1);

        result.Should().BeTrue();
        repositoryMock.Verify(x => x.DeleteCustomerAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenCustomerNotFound_ShouldReturnFalse()
    {
        var repositoryMock = new Mock<ICustomerRepository>();
        repositoryMock
            .Setup(x => x.DeleteCustomerAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new CustomerService(repositoryMock.Object);

        var result = await service.DeleteAsync(99);

        result.Should().BeFalse();
    }
}
