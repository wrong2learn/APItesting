using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;

namespace CrudTest.Application.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var normalizedPageNumber = pageNumber <= 0 ? 1 : pageNumber;
        var normalizedPageSize = pageSize <= 0 || pageSize > 100 ? 10 : pageSize;

        var (items, totalItems) = await _productRepository.GetPagedProductsAsync(normalizedPageNumber, normalizedPageSize, cancellationToken);

        return new PagedResult<ProductDto>
        {
            Items = items
                .Select(x => new ProductDto
                {
                    ProductId = x.ProductId,
                    Name = x.Name,
                    Price = x.Price,
                    CategoryName = x.CategoryName
                })
                .ToList(),
            PageNumber = normalizedPageNumber,
            PageSize = normalizedPageSize,
            TotalItems = totalItems
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        var readModel = await _productRepository.GetProductByIdAsync(productId, cancellationToken);
        if (readModel is null)
            return null;

        return new ProductDto
        {
            ProductId = readModel.ProductId,
            Name = readModel.Name,
            Price = readModel.Price,
            CategoryName = readModel.CategoryName
        };
    }

    public async Task<int> CreateAsync(CreateProductDto command, CancellationToken cancellationToken = default)
    {
        return await _productRepository.CreateProductAsync(command.Name, command.Price, command.CategoryId, cancellationToken);
    }

    public async Task<bool> UpdateAsync(UpdateProductDto command, CancellationToken cancellationToken = default)
    {
        return await _productRepository.UpdateProductAsync(command.ProductId, command.Name, command.Price, command.CategoryId, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken = default)
    {
        return await _productRepository.DeleteProductAsync(productId, cancellationToken);
    }
}
