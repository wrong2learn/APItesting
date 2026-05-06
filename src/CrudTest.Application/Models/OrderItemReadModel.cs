namespace CrudTest.Application.Models;

public sealed class OrderItemReadModel
{
    public required string ProductName { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
}
