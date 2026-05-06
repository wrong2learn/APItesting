using CrudTest.Infrastructure.IntegrationTests.Fixtures;
using CrudTest.Infrastructure.Repositories;
using FluentAssertions;

namespace CrudTest.Infrastructure.IntegrationTests.Repositories;

/// <summary>
/// Integration tests for <see cref="ProductRepository"/>.
///
/// These tests execute real SQL queries against the SQL Server database seeded by
/// docker/sql/01-init.sql. Unlike unit tests (which mock the repository) and HTTP
/// tests (which mock the service), here the full infrastructure stack is exercised:
/// EF Core mappings, FK joins, pagination ordering, and SQL Server engine behavior.
///
/// PREREQUISITE: run "docker compose up -d" and wait for the init container to finish
/// before running these tests.
///
/// To skip integration tests in a CI pipeline that has no Docker available, filter
/// them out with:
///   dotnet test --filter "Category!=Integration"
/// </summary>
[Trait("Category", "Integration")]
public sealed class ProductRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public ProductRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetPagedProductsAsync_FirstPage_ShouldReturnRequestedPageSize()
    {
        // Arrange: the real repository is backed by SQL Server via EF Core.
        var repository = new ProductRepository(_fixture.DbContext);

        // Act: fetch page 1, 2 items per page.
        var (items, totalItems) = await repository.GetPagedProductsAsync(1, 2);

        // Assert: page contains exactly 2 items; total reflects the full dataset
        // Note: We verify count >= 6 because integration tests may add products
        items.Should().HaveCount(2);
        totalItems.Should().BeGreaterThanOrEqualTo(6);
    }

    [Fact]
    public async Task GetPagedProductsAsync_LastPage_ShouldReturnRemainingItems()
    {
        // Arrange
        var repository = new ProductRepository(_fixture.DbContext);

        // Act: get all products to find the last page
        var (allItems, totalItems) = await repository.GetPagedProductsAsync(1, 1000);
        var lastPageNumber = (int)Math.Ceiling(totalItems / 2.0);

        // Fetch the actual last page (2 items per page)
        var (items, _) = await repository.GetPagedProductsAsync(lastPageNumber, 2);

        // Assert: last page has the remaining items (1 or 2 depending on total)
        items.Should().NotBeEmpty();
        items.Count.Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public async Task GetPagedProductsAsync_ShouldIncludeCategoryName()
    {
        // Verify that the JOIN between Product and Category is correctly mapped:
        // CategoryName must be populated for every item (no null FK issues).
        var repository = new ProductRepository(_fixture.DbContext);

        var (items, _) = await repository.GetPagedProductsAsync(1, 10);

        items.Should().AllSatisfy(p =>
            p.CategoryName.Should().NotBeNullOrWhiteSpace(
                because: "every product must be linked to a category via FK"));
    }

    [Fact]
    public async Task GetPagedProductsAsync_PageBeyondData_ShouldReturnEmptyItems()
    {
        // Verify pagination boundary: a page number past the last row returns an
        // empty list while TotalItems still reflects the full unfiltered count.
        var repository = new ProductRepository(_fixture.DbContext);

        var (items, totalItems) = await repository.GetPagedProductsAsync(1000, 10);

        items.Should().BeEmpty();
        totalItems.Should().BeGreaterThanOrEqualTo(6);
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenProductExists_ShouldReturnProductDto()
    {
        var repository = new ProductRepository(_fixture.DbContext);

        var result = await repository.GetProductByIdAsync(1);

        result.Should().NotBeNull();
        result!.ProductId.Should().Be(1);
        result.Name.Should().NotBeNullOrEmpty();
        result.CategoryName.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenProductNotFound_ShouldReturnNull()
    {
        var repository = new ProductRepository(_fixture.DbContext);

        var result = await repository.GetProductByIdAsync(9999);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateProductAsync_ShouldInsertAndReturnId()
    {
        var repository = new ProductRepository(_fixture.DbContext);

        var newProductId = await repository.CreateProductAsync("Integration Test Product", 99.99m, 1);

        newProductId.Should().BeGreaterThan(0);
        
        // Verify the product was actually inserted by querying it back
        var created = await repository.GetProductByIdAsync(newProductId);
        created.Should().NotBeNull();
        created!.Name.Should().Be("Integration Test Product");
        created.Price.Should().Be(99.99m);
    }

    [Fact]
    public async Task UpdateProductAsync_WhenProductExists_ShouldUpdateAndReturnTrue()
    {
        var repository = new ProductRepository(_fixture.DbContext);
        var originalProduct = await repository.GetProductByIdAsync(1);
        originalProduct.Should().NotBeNull();

        var result = await repository.UpdateProductAsync(1, "Updated Product Name", 150.00m, 1);

        result.Should().BeTrue();
        
        // Verify the update actually persisted
        var updated = await repository.GetProductByIdAsync(1);
        updated!.Name.Should().Be("Updated Product Name");
        updated.Price.Should().Be(150.00m);
    }

    [Fact]
    public async Task UpdateProductAsync_WhenProductNotFound_ShouldReturnFalse()
    {
        var repository = new ProductRepository(_fixture.DbContext);

        var result = await repository.UpdateProductAsync(9999, "Name", 50m, 1);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteProductAsync_WhenProductExists_ShouldDeleteAndReturnTrue()
    {
        var repository = new ProductRepository(_fixture.DbContext);
        
        // Create a product to delete
        var productId = await repository.CreateProductAsync("Product To Delete", 50m, 1);
        var created = await repository.GetProductByIdAsync(productId);
        created.Should().NotBeNull();

        var result = await repository.DeleteProductAsync(productId);

        result.Should().BeTrue();
        
        // Verify it was actually deleted
        var deleted = await repository.GetProductByIdAsync(productId);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task DeleteProductAsync_WhenProductNotFound_ShouldReturnFalse()
    {
        var repository = new ProductRepository(_fixture.DbContext);

        var result = await repository.DeleteProductAsync(9999);

        result.Should().BeFalse();
    }
}
