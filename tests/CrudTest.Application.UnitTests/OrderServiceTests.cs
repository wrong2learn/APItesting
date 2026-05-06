using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;
using CrudTest.Application.Services;
using FluentAssertions;
using Moq;

namespace CrudTest.Application.UnitTests;

// Pure unit tests: repository is mocked, no database involved.
public sealed class OrderServiceTests
{
    [Fact]
    public async Task GetPagedAsync_ShouldMapAndReturnPagedResult()
    {
        var repositoryMock = new Mock<IOrderRepository>();
        repositoryMock
            .Setup(x => x.GetPagedOrdersAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                new List<OrderSummaryReadModel>
                {
                    new() { OrderId = 1, CustomerFullName = "Alice Rossi", OrderStatusName = "Paid",    CreatedAtUtc = DateTime.UtcNow, ItemCount = 2, TotalAmount = 239.89m },
                    new() { OrderId = 2, CustomerFullName = "Bob Bianchi",  OrderStatusName = "Pending", CreatedAtUtc = DateTime.UtcNow, ItemCount = 1, TotalAmount = 178.00m }
                } as IReadOnlyList<OrderSummaryReadModel>,
                2));

        var service = new OrderService(repositoryMock.Object);

        var result = await service.GetPagedAsync(1, 10);

        result.Items.Should().HaveCount(2);
        result.Items[0].OrderStatusName.Should().Be("Paid");
        result.TotalItems.Should().Be(2);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOrderExists_ShouldReturnDetailWithItems()
    {
        var repositoryMock = new Mock<IOrderRepository>();
        repositoryMock
            .Setup(x => x.GetOrderByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OrderDetailReadModel
            {
                OrderId = 1,
                CustomerFullName = "Alice Rossi",
                OrderStatusName = "Paid",
                CreatedAtUtc = DateTime.UtcNow,
                Items = new List<OrderItemReadModel>
                {
                    new() { ProductName = "Headphones", Quantity = 1, UnitPrice = 199.99m },
                    new() { ProductName = "Clean Architecture", Quantity = 1, UnitPrice = 39.90m }
                }
            });

        var service = new OrderService(repositoryMock.Object);

        var result = await service.GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Items.Should().HaveCount(2);
        // Verify that TotalAmount is computed from the items (no stored value, derived property).
        result.TotalAmount.Should().Be(239.89m);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOrderNotFound_ShouldReturnNull()
    {
        // This verifies the service correctly propagates a "not found" result from the repository.
        var repositoryMock = new Mock<IOrderRepository>();
        repositoryMock
            .Setup(x => x.GetOrderByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderDetailReadModel?)null);

        var service = new OrderService(repositoryMock.Object);

        var result = await service.GetByIdAsync(99);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldCallRepositoryAndReturnOrderId()
    {
        var repositoryMock = new Mock<IOrderRepository>();
        repositoryMock
            .Setup(x => x.CreateOrderAsync(1, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(42);

        var service = new OrderService(repositoryMock.Object);

        var result = await service.CreateAsync(new CreateOrderDto { CustomerId = 1, OrderStatusId = 1 });

        result.Should().Be(42);
        repositoryMock.Verify(x => x.CreateOrderAsync(1, 1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenSuccessful_ShouldReturnTrue()
    {
        var repositoryMock = new Mock<IOrderRepository>();
        repositoryMock
            .Setup(x => x.UpdateOrderStatusAsync(1, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new OrderService(repositoryMock.Object);

        var result = await service.UpdateStatusAsync(new UpdateOrderStatusDto { OrderId = 1, OrderStatusId = 2 });

        result.Should().BeTrue();
        repositoryMock.Verify(x => x.UpdateOrderStatusAsync(1, 2, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenOrderNotFound_ShouldReturnFalse()
    {
        var repositoryMock = new Mock<IOrderRepository>();
        repositoryMock
            .Setup(x => x.UpdateOrderStatusAsync(99, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new OrderService(repositoryMock.Object);

        var result = await service.UpdateStatusAsync(new UpdateOrderStatusDto { OrderId = 99, OrderStatusId = 2 });

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_WhenSuccessful_ShouldReturnTrue()
    {
        var repositoryMock = new Mock<IOrderRepository>();
        repositoryMock
            .Setup(x => x.DeleteOrderAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new OrderService(repositoryMock.Object);

        var result = await service.DeleteAsync(1);

        result.Should().BeTrue();
        repositoryMock.Verify(x => x.DeleteOrderAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenOrderNotFound_ShouldReturnFalse()
    {
        var repositoryMock = new Mock<IOrderRepository>();
        repositoryMock
            .Setup(x => x.DeleteOrderAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new OrderService(repositoryMock.Object);

        var result = await service.DeleteAsync(99);

        result.Should().BeFalse();
    }
}
