namespace CrudTest.Application.Models;

public sealed class ProductReadModel
{
    public required int ProductId { get; init; }

    public required string Name { get; init; }

    public required decimal Price { get; init; }

    public required string CategoryName { get; init; }
}
