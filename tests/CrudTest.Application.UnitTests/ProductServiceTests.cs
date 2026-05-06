using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;
using CrudTest.Application.Services;
using FluentAssertions;
using Moq;

namespace CrudTest.Application.UnitTests;

public sealed class ProductServiceTests
{
    [Fact]
    public async Task GetPagedAsync_ShouldMapAndReturnPagedResult()
    {
        // This is a pure unit test: repository behavior is mocked, no database is involved.
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.GetPagedProductsAsync(1, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                new List<ProductReadModel>
                {
                    new() { ProductId = 1, Name = "Headphones", Price = 100m, CategoryName = "Electronics" },
                    new() { ProductId = 2, Name = "Lamp", Price = 30m, CategoryName = "Home" }
                } as IReadOnlyList<ProductReadModel>,
                6));

        var service = new ProductService(repositoryMock.Object);

        // We validate mapping + pagination metadata produced by business logic.
        var result = await service.GetPagedAsync(1, 2);

        result.Items.Should().HaveCount(2);
        result.Items[0].Name.Should().Be("Headphones");
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(2);
        result.TotalItems.Should().Be(6);
        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldNormalizeInvalidPaginationValues()
    {
        // The service sanitizes invalid input before calling the repository.
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.GetPagedProductsAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<ProductReadModel>(), 0));

        var service = new ProductService(repositoryMock.Object);

        var result = await service.GetPagedAsync(0, 500);

        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        repositoryMock.Verify(x => x.GetPagedProductsAsync(1, 10, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ShouldReturnMappedDto()
    {
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.GetProductByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProductReadModel { ProductId = 1, Name = "Headphones", Price = 100m, CategoryName = "Electronics" });

        var service = new ProductService(repositoryMock.Object);

        var result = await service.GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.ProductId.Should().Be(1);
        result.Name.Should().Be("Headphones");
        result.Price.Should().Be(100m);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductNotFound_ShouldReturnNull()
    {
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.GetProductByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductReadModel?)null);

        var service = new ProductService(repositoryMock.Object);

        var result = await service.GetByIdAsync(99);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldCallRepositoryAndReturnProductId()
    {
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.CreateProductAsync("New Product", 50m, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(42);

        var service = new ProductService(repositoryMock.Object);

        var result = await service.CreateAsync(new CreateProductDto { Name = "New Product", Price = 50m, CategoryId = 1 });

        result.Should().Be(42);
        repositoryMock.Verify(x => x.CreateProductAsync("New Product", 50m, 1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenSuccessful_ShouldReturnTrue()
    {
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.UpdateProductAsync(1, "Updated Name", 75m, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new ProductService(repositoryMock.Object);

        var result = await service.UpdateAsync(new UpdateProductDto { ProductId = 1, Name = "Updated Name", Price = 75m, CategoryId = 2 });

        result.Should().BeTrue();
        repositoryMock.Verify(x => x.UpdateProductAsync(1, "Updated Name", 75m, 2, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductNotFound_ShouldReturnFalse()
    {
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.UpdateProductAsync(99, "Name", 50m, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new ProductService(repositoryMock.Object);

        var result = await service.UpdateAsync(new UpdateProductDto { ProductId = 99, Name = "Name", Price = 50m, CategoryId = 1 });

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_WhenSuccessful_ShouldReturnTrue()
    {
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.DeleteProductAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new ProductService(repositoryMock.Object);

        var result = await service.DeleteAsync(1);

        result.Should().BeTrue();
        repositoryMock.Verify(x => x.DeleteProductAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductNotFound_ShouldReturnFalse()
    {
        var repositoryMock = new Mock<IProductRepository>();
        repositoryMock
            .Setup(x => x.DeleteProductAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new ProductService(repositoryMock.Object);

        var result = await service.DeleteAsync(99);

        result.Should().BeFalse();
    }
}
