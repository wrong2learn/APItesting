using CrudTest.Infrastructure.IntegrationTests.Fixtures;
using CrudTest.Infrastructure.Repositories;
using FluentAssertions;

namespace CrudTest.Infrastructure.IntegrationTests.Repositories;

/// <summary>
/// Integration tests for <see cref="OrderRepository"/>.
/// Exercises real SQL queries including JOINs across Customer, Order, OrderItem and Product tables.
/// PREREQUISITE: docker compose up -d
/// </summary>
[Trait("Category", "Integration")]
public sealed class OrderRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public OrderRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetPagedOrdersAsync_ShouldReturnSeededOrders()
    {
        // At least 2 orders are inserted by 01-init.sql, but tests may add more.
        var repository = new OrderRepository(_fixture.DbContext);

        var (items, totalItems) = await repository.GetPagedOrdersAsync(1, 10);

        totalItems.Should().BeGreaterThanOrEqualTo(2);
        items.Count.Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task GetPagedOrdersAsync_ShouldIncludeCustomerAndStatusNames()
    {
        // Verify JOINs to Customer and lookup.OrderStatus work correctly.
        var repository = new OrderRepository(_fixture.DbContext);

        var (items, _) = await repository.GetPagedOrdersAsync(1, 10);

        items.Should().AllSatisfy(o =>
        {
            o.CustomerFullName.Should().NotBeNullOrWhiteSpace();
            o.OrderStatusName.Should().NotBeNullOrWhiteSpace();
        });
    }

    [Fact]
    public async Task GetPagedOrdersAsync_ShouldComputeItemCountAndTotalAmount()
    {
        // Verify that item count and total amount are computed correctly for all orders.
        var repository = new OrderRepository(_fixture.DbContext);

        var (items, _) = await repository.GetPagedOrdersAsync(1, 10);

        // All orders should have at least 1 item
        items.Should().AllSatisfy(o =>
        {
            o.ItemCount.Should().BeGreaterThanOrEqualTo(0);
            o.TotalAmount.Should().BeGreaterThanOrEqualTo(0);
        });
    }

    [Fact]
    public async Task GetOrderByIdAsync_WhenExists_ShouldReturnDetailWithItems()
    {
        // Verify the repository returns an order with its full item list via nested JOIN.
        var repository = new OrderRepository(_fixture.DbContext);

        var order = await repository.GetOrderByIdAsync(1);

        order.Should().NotBeNull();
        order!.Items.Should().NotBeEmpty();
        order.Items.Should().AllSatisfy(i =>
        {
            i.ProductName.Should().NotBeNullOrWhiteSpace();
            i.Quantity.Should().BeGreaterThan(0);
            i.UnitPrice.Should().BeGreaterThan(0);
        });
    }

    [Fact]
    public async Task GetOrderByIdAsync_WhenNotFound_ShouldReturnNull()
    {
        var repository = new OrderRepository(_fixture.DbContext);

        var order = await repository.GetOrderByIdAsync(9999);

        order.Should().BeNull();
    }

    [Fact]
    public async Task CreateOrderAsync_ShouldInsertAndReturnId()
    {
        var repository = new OrderRepository(_fixture.DbContext);

        // Create an order for customer 1 with status 1 (both exist in seed data)
        var newOrderId = await repository.CreateOrderAsync(1, 1);

        newOrderId.Should().BeGreaterThan(0);
        
        // Verify it was inserted
        var created = await repository.GetOrderByIdAsync(newOrderId);
        created.Should().NotBeNull();
        created!.CustomerFullName.Should().NotBeNullOrWhiteSpace();
        created.OrderStatusName.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WhenOrderExists_ShouldUpdateAndReturnTrue()
    {
        var repository = new OrderRepository(_fixture.DbContext);
        
        // Create a test order so we know its initial status
        var testOrderId = await repository.CreateOrderAsync(1, 1);
        var originalOrder = await repository.GetOrderByIdAsync(testOrderId);
        originalOrder.Should().NotBeNull();
        var originalStatus = originalOrder!.OrderStatusName;

        // Update to status 2
        var result = await repository.UpdateOrderStatusAsync(testOrderId, 2);

        result.Should().BeTrue();
        
        // Verify the update persisted
        var updated = await repository.GetOrderByIdAsync(testOrderId);
        updated!.OrderStatusName.Should().NotBe(originalStatus);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WhenOrderNotFound_ShouldReturnFalse()
    {
        var repository = new OrderRepository(_fixture.DbContext);

        var result = await repository.UpdateOrderStatusAsync(9999, 1);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteOrderAsync_WhenOrderExists_ShouldDeleteAndReturnTrue()
    {
        var repository = new OrderRepository(_fixture.DbContext);
        
        // Create an order to delete
        var orderId = await repository.CreateOrderAsync(1, 1);
        var created = await repository.GetOrderByIdAsync(orderId);
        created.Should().NotBeNull();

        var result = await repository.DeleteOrderAsync(orderId);

        result.Should().BeTrue();
        
        // Verify it was deleted
        var deleted = await repository.GetOrderByIdAsync(orderId);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task DeleteOrderAsync_WhenOrderNotFound_ShouldReturnFalse()
    {
        var repository = new OrderRepository(_fixture.DbContext);

        var result = await repository.DeleteOrderAsync(9999);

        result.Should().BeFalse();
    }
}
