using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;
using CrudTest.Infrastructure.Persistence;
using CrudTest.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudTest.Infrastructure.Repositories;

// Order Service bounded context.
// In a real microservices setup this repository would live in a separate "Order Service" deployable.
public sealed class OrderRepository : IOrderRepository
{
    private readonly CatalogDbContext _dbContext;

    public OrderRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyList<OrderSummaryReadModel> Items, int TotalItems)> GetPagedOrdersAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAtUtc);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderSummaryReadModel
            {
                OrderId = o.OrderId,
                CustomerFullName = o.Customer.FullName,
                OrderStatusName = o.OrderStatus.Name,
                CreatedAtUtc = o.CreatedAtUtc,
                ItemCount = o.OrderItems.Count,
                TotalAmount = o.OrderItems.Sum(i => i.Quantity * i.UnitPrice)
            })
            .ToListAsync(cancellationToken);

        return (items, totalItems);
    }

    public async Task<OrderDetailReadModel?> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .Where(o => o.OrderId == orderId)
            .Select(o => new OrderDetailReadModel
            {
                OrderId = o.OrderId,
                CustomerFullName = o.Customer.FullName,
                OrderStatusName = o.OrderStatus.Name,
                CreatedAtUtc = o.CreatedAtUtc,
                Items = o.OrderItems
                    .Select(i => new OrderItemReadModel
                    {
                        ProductName = i.Product.Name,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateOrderAsync(int customerId, int orderStatusId, CancellationToken cancellationToken = default)
    {
        var order = new Order
        {
            CustomerId = customerId,
            OrderStatusId = orderStatusId,
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return order.OrderId;
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, int orderStatusId, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.Orders.FindAsync(new object[] { orderId }, cancellationToken: cancellationToken);
        if (order is null)
            return false;

        order.OrderStatusId = orderStatusId;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.Orders.FindAsync(new object[] { orderId }, cancellationToken: cancellationToken);
        if (order is null)
            return false;

        _dbContext.Orders.Remove(order);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
