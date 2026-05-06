using CrudTest.Application.Models;

namespace CrudTest.Application.Abstractions;

public interface IOrderRepository
{
    Task<(IReadOnlyList<OrderSummaryReadModel> Items, int TotalItems)> GetPagedOrdersAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<OrderDetailReadModel?> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default);

    Task<int> CreateOrderAsync(int customerId, int orderStatusId, CancellationToken cancellationToken = default);

    Task<bool> UpdateOrderStatusAsync(int orderId, int orderStatusId, CancellationToken cancellationToken = default);

    Task<bool> DeleteOrderAsync(int orderId, CancellationToken cancellationToken = default);
}
