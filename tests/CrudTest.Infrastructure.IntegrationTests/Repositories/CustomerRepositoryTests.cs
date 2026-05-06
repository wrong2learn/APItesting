using CrudTest.Infrastructure.IntegrationTests.Fixtures;
using CrudTest.Infrastructure.Repositories;
using FluentAssertions;

namespace CrudTest.Infrastructure.IntegrationTests.Repositories;

/// <summary>
/// Integration tests for <see cref="CustomerRepository"/>.
/// Exercises real SQL queries against the seed data from docker/sql/01-init.sql.
/// PREREQUISITE: docker compose up -d
/// </summary>
[Trait("Category", "Integration")]
public sealed class CustomerRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public CustomerRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetPagedCustomersAsync_ShouldReturnSeededCustomers()
    {
        // At least 1 customer exists from seeded data
        var repository = new CustomerRepository(_fixture.DbContext);

        var (items, totalItems) = await repository.GetPagedCustomersAsync(1, 10);

        totalItems.Should().BeGreaterThanOrEqualTo(1);
        items.Count.Should().BeGreaterThanOrEqualTo(1);
        items.Should().AllSatisfy(c => c.Email.Should().NotBeNullOrWhiteSpace());
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WhenExists_ShouldReturnCustomer()
    {
        var repository = new CustomerRepository(_fixture.DbContext);

        // Get all customers and verify the first one exists
        var (items, _) = await repository.GetPagedCustomersAsync(1, 100);
        items.Count.Should().BeGreaterThanOrEqualTo(1);
        
        var firstCustomerId = items.First().CustomerId;
        var customer = await repository.GetCustomerByIdAsync(firstCustomerId);

        customer.Should().NotBeNull();
        customer!.CustomerId.Should().Be(firstCustomerId);
        customer.Email.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WhenNotFound_ShouldReturnNull()
    {
        // Verify the repository returns null for a non-existent primary key.
        var repository = new CustomerRepository(_fixture.DbContext);

        var customer = await repository.GetCustomerByIdAsync(9999);

        customer.Should().BeNull();
    }

    [Fact]
    public async Task CreateCustomerAsync_ShouldInsertAndReturnId()
    {
        var repository = new CustomerRepository(_fixture.DbContext);
        
        // Use a unique email to avoid constraint violations from previous test runs
        var uniqueEmail = $"test_{DateTime.UtcNow.Ticks}@example.com";

        var newCustomerId = await repository.CreateCustomerAsync(uniqueEmail, "New Customer");

        newCustomerId.Should().BeGreaterThan(0);
        
        // Verify the customer was actually inserted
        var created = await repository.GetCustomerByIdAsync(newCustomerId);
        created.Should().NotBeNull();
        created!.Email.Should().Be(uniqueEmail);
        created.FullName.Should().Be("New Customer");
    }

    [Fact]
    public async Task UpdateCustomerAsync_WhenCustomerExists_ShouldUpdateAndReturnTrue()
    {
        var repository = new CustomerRepository(_fixture.DbContext);
        
        // Create a test customer first with unique email
        var testEmail = $"test_{DateTime.UtcNow.Ticks}@example.com";
        var customerId = await repository.CreateCustomerAsync(testEmail, "Original Name");
        var originalCustomer = await repository.GetCustomerByIdAsync(customerId);
        originalCustomer.Should().NotBeNull();

        // Update to another unique email to avoid constraint violations
        var updatedEmail = $"updated_{DateTime.UtcNow.Ticks}@example.com";
        var result = await repository.UpdateCustomerAsync(customerId, updatedEmail, "Updated Name");

        result.Should().BeTrue();
        
        // Verify the update persisted
        var updated = await repository.GetCustomerByIdAsync(customerId);
        updated!.Email.Should().Be(updatedEmail);
        updated.FullName.Should().Be("Updated Name");
    }

    [Fact]
    public async Task UpdateCustomerAsync_WhenCustomerNotFound_ShouldReturnFalse()
    {
        var repository = new CustomerRepository(_fixture.DbContext);

        var result = await repository.UpdateCustomerAsync(999999, $"email_{DateTime.UtcNow.Ticks}@example.com", "Name");

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteCustomerAsync_WhenCustomerExists_ShouldDeleteAndReturnTrue()
    {
        var repository = new CustomerRepository(_fixture.DbContext);
        
        // Create a test customer to delete
        var testEmail = $"test_{DateTime.UtcNow.Ticks}@example.com";
        var customerId = await repository.CreateCustomerAsync(testEmail, "Customer To Delete");
        var created = await repository.GetCustomerByIdAsync(customerId);
        created.Should().NotBeNull();

        var result = await repository.DeleteCustomerAsync(customerId);

        result.Should().BeTrue();
        
        // Verify it was deleted
        var deleted = await repository.GetCustomerByIdAsync(customerId);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task DeleteCustomerAsync_WhenCustomerNotFound_ShouldReturnFalse()
    {
        var repository = new CustomerRepository(_fixture.DbContext);

        var result = await repository.DeleteCustomerAsync(999999);

        result.Should().BeFalse();
    }
}
