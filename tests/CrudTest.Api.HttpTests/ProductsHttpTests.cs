using System.Net;
using System.Net.Http.Json;
using CrudTest.Application.Models;
using CrudTest.Application.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CrudTest.Api.HttpTests;

public sealed class ProductsHttpTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsHttpTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace the real service with a fake to run HTTP tests without SQL Server.
                services.RemoveAll<IProductService>();
                services.AddSingleton<IProductService>(new FakeProductService());
            });
        });
    }

    [Fact]
    public async Task GetProducts_ShouldReturnPagedCustomResponse()
    {
        // This is an HTTP-level test against the in-memory test server.
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products?pageNumber=1&pageSize=2");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<ProductDto>>>();

        payload.Should().NotBeNull();
        payload!.Success.Should().BeTrue();
        payload.Data.Should().NotBeNull();
        payload.Data!.Items.Should().HaveCount(2);
        payload.Data.TotalItems.Should().Be(4);
        payload.Data.TotalPages.Should().Be(2);    }

    [Fact]
    public async Task GetProductById_WhenExists_ShouldReturn200()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<ProductDto>>();
        payload!.Data!.Name.Should().Be("Headphones");
    }

    [Fact]
    public async Task GetProductById_WhenNotFound_ShouldReturn404()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products/99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProduct_WithValidData_ShouldReturn201()
    {
        var client = _factory.CreateClient();
        var request = new CreateProductDto { Name = "New Product", Price = 50m, CategoryId = 1 };

        var response = await client.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
        payload!.Success.Should().BeTrue();
        payload.Data.Should().Be(999);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_ShouldReturn400()
    {
        var client = _factory.CreateClient();
        var request = new CreateProductDto { Name = "", Price = -10, CategoryId = 0 };

        var response = await client.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateProduct_WithValidData_ShouldReturn200()
    {
        var client = _factory.CreateClient();
        var request = new UpdateProductDto { ProductId = 1, Name = "Updated", Price = 75m, CategoryId = 2 };

        var response = await client.PutAsJsonAsync("/api/products/1", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        payload!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteProduct_WhenExists_ShouldReturn200()
    {
        var client = _factory.CreateClient();

        var response = await client.DeleteAsync("/api/products/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        payload!.Success.Should().BeTrue();
    }

    private sealed class FakeProductService : IProductService
    {
        // Deterministic in-memory dataset used by HTTP tests.
        private static readonly IReadOnlyList<ProductDto> AllProducts =
        [
            new ProductDto { ProductId = 1, Name = "Headphones", Price = 100m, CategoryName = "Electronics" },
            new ProductDto { ProductId = 2, Name = "Speaker", Price = 80m, CategoryName = "Electronics" },
            new ProductDto { ProductId = 3, Name = "Book", Price = 40m, CategoryName = "Books" },
            new ProductDto { ProductId = 4, Name = "Lamp", Price = 25m, CategoryName = "Home" }
        ];

        public Task<PagedResult<ProductDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var normalizedPageNumber = pageNumber <= 0 ? 1 : pageNumber;
            var normalizedPageSize = pageSize <= 0 ? 10 : pageSize;

            var items = AllProducts
                .Skip((normalizedPageNumber - 1) * normalizedPageSize)
                .Take(normalizedPageSize)
                .ToList();

            var result = new PagedResult<ProductDto>
            {
                Items = items,
                PageNumber = normalizedPageNumber,
                PageSize = normalizedPageSize,
                TotalItems = AllProducts.Count
            };

            return Task.FromResult(result);
        }

        public Task<ProductDto?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
        {
            var product = AllProducts.FirstOrDefault(p => p.ProductId == productId);
            return Task.FromResult(product);
        }

        public Task<int> CreateAsync(CreateProductDto command, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(999);
        }

        public Task<bool> UpdateAsync(UpdateProductDto command, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }
    }
}