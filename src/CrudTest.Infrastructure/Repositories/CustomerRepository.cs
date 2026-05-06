using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;
using CrudTest.Infrastructure.Persistence;
using CrudTest.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudTest.Infrastructure.Repositories;

// Order Service bounded context.
// In a real microservices setup this repository would live in a separate "Order Service" deployable.
public sealed class CustomerRepository : ICustomerRepository
{
    private readonly CatalogDbContext _dbContext;

    public CustomerRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyList<CustomerReadModel> Items, int TotalItems)> GetPagedCustomersAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.CustomerId);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerReadModel
            {
                CustomerId = c.CustomerId,
                Email = c.Email,
                FullName = c.FullName
            })
            .ToListAsync(cancellationToken);

        return (items, totalItems);
    }

    public async Task<CustomerReadModel?> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .Where(c => c.CustomerId == customerId)
            .Select(c => new CustomerReadModel
            {
                CustomerId = c.CustomerId,
                Email = c.Email,
                FullName = c.FullName
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateCustomerAsync(string email, string fullName, CancellationToken cancellationToken = default)
    {
        var customer = new Customer { Email = email, FullName = fullName };
        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return customer.CustomerId;
    }

    public async Task<bool> UpdateCustomerAsync(int customerId, string email, string fullName, CancellationToken cancellationToken = default)
    {
        var customer = await _dbContext.Customers.FindAsync(new object[] { customerId }, cancellationToken: cancellationToken);
        if (customer is null)
            return false;

        customer.Email = email;
        customer.FullName = fullName;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteCustomerAsync(int customerId, CancellationToken cancellationToken = default)
    {
        var customer = await _dbContext.Customers.FindAsync(new object[] { customerId }, cancellationToken: cancellationToken);
        if (customer is null)
            return false;

        _dbContext.Customers.Remove(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
