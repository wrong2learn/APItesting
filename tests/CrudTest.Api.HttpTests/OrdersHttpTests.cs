using System.Net;
using System.Net.Http.Json;
using CrudTest.Application.Models;
using CrudTest.Application.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CrudTest.Api.HttpTests;

// HTTP tests: the real API pipeline (routing, serialization, controller) is exercised via
// WebApplicationFactory. IOrderService is replaced with a fake, so no database is needed.
public sealed class OrdersHttpTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public OrdersHttpTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace real service with a fake to keep tests database-free.
                services.RemoveAll<IOrderService>();
                services.AddSingleton<IOrderService>(new FakeOrderService());
            });
        });
    }

    [Fact]
    public async Task GetOrders_ShouldReturnPagedCustomResponse()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/orders?pageNumber=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<OrderSummaryDto>>>();
        payload!.Success.Should().BeTrue();
        payload.Data!.Items.Should().HaveCount(2);
        payload.Data.TotalItems.Should().Be(2);
    }

    [Fact]
    public async Task GetOrderById_WhenExists_ShouldReturnDetailWithItems()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/orders/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<OrderDetailDto>>();
        payload!.Data!.Items.Should().HaveCount(2);
        payload.Data.TotalAmount.Should().Be(239.89m);
    }

    [Fact]
    public async Task GetOrderById_WhenNotFound_ShouldReturn404()
    {
        // Verifies that the controller correctly returns 404 when the service returns null.
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/orders/99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);    }

    [Fact]
    public async Task CreateOrder_WithValidData_ShouldReturn201()
    {
        var client = _factory.CreateClient();
        var request = new CreateOrderDto { CustomerId = 1, OrderStatusId = 1 };

        var response = await client.PostAsJsonAsync("/api/orders", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
        payload!.Success.Should().BeTrue();
        payload.Data.Should().Be(999);
    }

    [Fact]
    public async Task CreateOrder_WithInvalidData_ShouldReturn400()
    {
        var client = _factory.CreateClient();
        var request = new CreateOrderDto { CustomerId = 0, OrderStatusId = 0 };

        var response = await client.PostAsJsonAsync("/api/orders", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateOrderStatus_WithValidData_ShouldReturn200()
    {
        var client = _factory.CreateClient();
        var request = new UpdateOrderStatusDto { OrderId = 1, OrderStatusId = 2 };

        var response = await client.PutAsJsonAsync("/api/orders/1/status", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        payload!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteOrder_WhenExists_ShouldReturn200()
    {
        var client = _factory.CreateClient();

        var response = await client.DeleteAsync("/api/orders/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        payload!.Success.Should().BeTrue();
    }

    private sealed class FakeOrderService : IOrderService
    {
        // Deterministic in-memory dataset used by HTTP tests.
        private static readonly IReadOnlyList<OrderSummaryDto> AllSummaries =
        [
            new OrderSummaryDto { OrderId = 1, CustomerFullName = "Alice Rossi", OrderStatusName = "Paid",    CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), ItemCount = 2, TotalAmount = 239.89m },
            new OrderSummaryDto { OrderId = 2, CustomerFullName = "Bob Bianchi",  OrderStatusName = "Pending", CreatedAtUtc = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc), ItemCount = 1, TotalAmount = 178.00m }
        ];

        private static readonly OrderDetailDto Order1Detail = new()
        {
            OrderId = 1,
            CustomerFullName = "Alice Rossi",
            OrderStatusName = "Paid",
            CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Items =
            [
                new OrderItemDto { ProductName = "Noise Cancelling Headphones", Quantity = 1, UnitPrice = 199.99m },
                new OrderItemDto { ProductName = "Clean Architecture",           Quantity = 1, UnitPrice = 39.90m }
            ]
        };

        public Task<PagedResult<OrderSummaryDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var pn = pageNumber <= 0 ? 1 : pageNumber;
            var ps = pageSize <= 0 ? 10 : pageSize;
            return Task.FromResult(new PagedResult<OrderSummaryDto>
            {
                Items = AllSummaries.Skip((pn - 1) * ps).Take(ps).ToList(),
                PageNumber = pn,
                PageSize = ps,
                TotalItems = AllSummaries.Count
            });
        }

        public Task<OrderDetailDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            OrderDetailDto? result = orderId == 1 ? Order1Detail : null;
            return Task.FromResult(result);
        }

        public Task<int> CreateAsync(CreateOrderDto command, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(999);
        }

        public Task<bool> UpdateStatusAsync(UpdateOrderStatusDto command, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int orderId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }
    }
}
