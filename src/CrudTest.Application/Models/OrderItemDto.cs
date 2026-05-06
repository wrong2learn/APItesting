namespace CrudTest.Application.Models;

public sealed class OrderItemDto
{
    public required string ProductName { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public decimal LineTotal => Quantity * UnitPrice;
}
