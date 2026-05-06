using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;

namespace CrudTest.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<PagedResult<CustomerDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var normalizedPageNumber = pageNumber <= 0 ? 1 : pageNumber;
        var normalizedPageSize = pageSize <= 0 || pageSize > 100 ? 10 : pageSize;

        var (items, totalItems) = await _customerRepository.GetPagedCustomersAsync(normalizedPageNumber, normalizedPageSize, cancellationToken);

        return new PagedResult<CustomerDto>
        {
            Items = items.Select(x => new CustomerDto
            {
                CustomerId = x.CustomerId,
                Email = x.Email,
                FullName = x.FullName
            }).ToList(),
            PageNumber = normalizedPageNumber,
            PageSize = normalizedPageSize,
            TotalItems = totalItems
        };
    }

    public async Task<CustomerDto?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        var readModel = await _customerRepository.GetCustomerByIdAsync(customerId, cancellationToken);
        if (readModel is null)
            return null;

        return new CustomerDto
        {
            CustomerId = readModel.CustomerId,
            Email = readModel.Email,
            FullName = readModel.FullName
        };
    }

    public async Task<int> CreateAsync(CreateCustomerDto command, CancellationToken cancellationToken = default)
    {
        return await _customerRepository.CreateCustomerAsync(command.Email, command.FullName, cancellationToken);
    }

    public async Task<bool> UpdateAsync(UpdateCustomerDto command, CancellationToken cancellationToken = default)
    {
        return await _customerRepository.UpdateCustomerAsync(command.CustomerId, command.Email, command.FullName, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int customerId, CancellationToken cancellationToken = default)
    {
        return await _customerRepository.DeleteCustomerAsync(customerId, cancellationToken);
    }
}
