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
// WebApplicationFactory. ICustomerService is replaced with a fake, so no database is needed.
public sealed class CustomersHttpTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CustomersHttpTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace real service with a fake to keep tests database-free.
                services.RemoveAll<ICustomerService>();
                services.AddSingleton<ICustomerService>(new FakeCustomerService());
            });
        });
    }

    [Fact]
    public async Task GetCustomers_ShouldReturnPagedCustomResponse()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/customers?pageNumber=1&pageSize=1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<CustomerDto>>>();
        payload!.Success.Should().BeTrue();
        payload.Data!.Items.Should().HaveCount(1);
        payload.Data.TotalItems.Should().Be(2);
        payload.Data.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task GetCustomerById_WhenExists_ShouldReturn200()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/customers/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<CustomerDto>>();
        payload!.Data!.FullName.Should().Be("Alice Rossi");
    }

    [Fact]
    public async Task GetCustomerById_WhenNotFound_ShouldReturn404()
    {
        // Verifies that the controller correctly returns 404 when the service returns null.
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/customers/99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);    }

    [Fact]
    public async Task CreateCustomer_WithValidData_ShouldReturn201()
    {
        var client = _factory.CreateClient();
        var request = new CreateCustomerDto { Email = "newcust@example.com", FullName = "New Customer" };

        var response = await client.PostAsJsonAsync("/api/customers", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
        payload!.Success.Should().BeTrue();
        payload.Data.Should().Be(999);
    }

    [Fact]
    public async Task CreateCustomer_WithInvalidData_ShouldReturn400()
    {
        var client = _factory.CreateClient();
        var request = new CreateCustomerDto { Email = "", FullName = "" };

        var response = await client.PostAsJsonAsync("/api/customers", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateCustomer_WithValidData_ShouldReturn200()
    {
        var client = _factory.CreateClient();
        var request = new UpdateCustomerDto { CustomerId = 1, Email = "updated@example.com", FullName = "Updated Name" };

        var response = await client.PutAsJsonAsync("/api/customers/1", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        payload!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteCustomer_WhenExists_ShouldReturn200()
    {
        var client = _factory.CreateClient();

        var response = await client.DeleteAsync("/api/customers/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        payload!.Success.Should().BeTrue();
    }

    private sealed class FakeCustomerService : ICustomerService
    {
        // Deterministic in-memory dataset used by HTTP tests.
        private static readonly IReadOnlyList<CustomerDto> All =
        [
            new CustomerDto { CustomerId = 1, Email = "alice@example.com", FullName = "Alice Rossi" },
            new CustomerDto { CustomerId = 2, Email = "bob@example.com",   FullName = "Bob Bianchi" }
        ];

        public Task<PagedResult<CustomerDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var pn = pageNumber <= 0 ? 1 : pageNumber;
            var ps = pageSize <= 0 ? 10 : pageSize;
            return Task.FromResult(new PagedResult<CustomerDto>
            {
                Items = All.Skip((pn - 1) * ps).Take(ps).ToList(),
                PageNumber = pn,
                PageSize = ps,
                TotalItems = All.Count
            });
        }

        public Task<CustomerDto?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default)
        {
            var item = All.FirstOrDefault(c => c.CustomerId == customerId);
            return Task.FromResult(item);
        }

        public Task<int> CreateAsync(CreateCustomerDto command, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(999);
        }

        public Task<bool> UpdateAsync(UpdateCustomerDto command, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }
    }
}
