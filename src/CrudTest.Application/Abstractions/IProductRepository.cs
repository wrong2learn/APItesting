using CrudTest.Application.Models;

namespace CrudTest.Application.Abstractions;

public interface IProductRepository
{
    Task<(IReadOnlyList<ProductReadModel> Items, int TotalItems)> GetPagedProductsAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<ProductReadModel?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<int> CreateProductAsync(string name, decimal price, int categoryId, CancellationToken cancellationToken = default);
    Task<bool> UpdateProductAsync(int productId, string name, decimal price, int categoryId, CancellationToken cancellationToken = default);
    Task<bool> DeleteProductAsync(int productId, CancellationToken cancellationToken = default);
}