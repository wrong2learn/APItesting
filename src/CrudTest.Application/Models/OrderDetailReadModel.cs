namespace CrudTest.Application.Models;

public sealed class OrderDetailReadModel
{
    public required int OrderId { get; init; }
    public required string CustomerFullName { get; init; }
    public required string OrderStatusName { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required IReadOnlyList<OrderItemReadModel> Items { get; init; }
}
