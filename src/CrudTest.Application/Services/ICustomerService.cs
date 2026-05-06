using CrudTest.Application.Models;

namespace CrudTest.Application.Services;

// Order Service bounded context: Customers, Orders, OrderItems.
// In a real microservices setup this interface would live in a separate "Order Service" deployable.
public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<CustomerDto?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(CreateCustomerDto command, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(UpdateCustomerDto command, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int customerId, CancellationToken cancellationToken = default);
}
