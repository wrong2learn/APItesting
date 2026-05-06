namespace CrudTest.Application.Models;

public sealed class OrderSummaryReadModel
{
    public required int OrderId { get; init; }
    public required string CustomerFullName { get; init; }
    public required string OrderStatusName { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required int ItemCount { get; init; }
    public required decimal TotalAmount { get; init; }
}
