using CrudTest.Application.Models;

namespace CrudTest.Application.Services;

// Order Service bounded context: Customers, Orders, OrderItems.
// In a real microservices setup this interface would live in a separate "Order Service" deployable.
public interface IOrderService
{
    Task<PagedResult<OrderSummaryDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<OrderDetailDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(CreateOrderDto command, CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(UpdateOrderStatusDto command, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int orderId, CancellationToken cancellationToken = default);
}
