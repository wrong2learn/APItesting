using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;
using CrudTest.Infrastructure.Persistence;
using CrudTest.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudTest.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly CatalogDbContext _dbContext;

    public ProductRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyList<ProductReadModel> Items, int TotalItems)> GetPagedProductsAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .OrderBy(x => x.ProductId);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ProductReadModel
            {
                ProductId = x.ProductId,
                Name = x.Name,
                Price = x.Price,
                CategoryName = x.Category.Name
            })
            .ToListAsync(cancellationToken);

        return (items, totalItems);
    }

    public async Task<ProductReadModel?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .Where(x => x.ProductId == productId)
            .Select(x => new ProductReadModel
            {
                ProductId = x.ProductId,
                Name = x.Name,
                Price = x.Price,
                CategoryName = x.Category.Name
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateProductAsync(string name, decimal price, int categoryId, CancellationToken cancellationToken = default)
    {
        var product = new Product { Name = name, Price = price, CategoryId = categoryId };
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return product.ProductId;
    }

    public async Task<bool> UpdateProductAsync(int productId, string name, decimal price, int categoryId, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products.FindAsync(new object[] { productId }, cancellationToken: cancellationToken);
        if (product is null)
            return false;

        product.Name = name;
        product.Price = price;
        product.CategoryId = categoryId;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products.FindAsync(new object[] { productId }, cancellationToken: cancellationToken);
        if (product is null)
            return false;

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
