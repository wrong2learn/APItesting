using CrudTest.Application.Models;

namespace CrudTest.Application.Abstractions;

public interface ICustomerRepository
{
    Task<(IReadOnlyList<CustomerReadModel> Items, int TotalItems)> GetPagedCustomersAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<CustomerReadModel?> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default);

    Task<int> CreateCustomerAsync(string email, string fullName, CancellationToken cancellationToken = default);

    Task<bool> UpdateCustomerAsync(int customerId, string email, string fullName, CancellationToken cancellationToken = default);

    Task<bool> DeleteCustomerAsync(int customerId, CancellationToken cancellationToken = default);
}
