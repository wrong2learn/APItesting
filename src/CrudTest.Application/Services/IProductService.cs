using CrudTest.Application.Models;

namespace CrudTest.Application.Services;

// Catalog Service bounded context: Products, Categories.
// In a real microservices setup this interface would live in a separate "Catalog Service" deployable.
public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ProductDto?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(CreateProductDto command, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(UpdateProductDto command, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken = default);
}
