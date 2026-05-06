namespace CrudTest.Application.Models;

public sealed class OrderDetailDto
{
    public required int OrderId { get; init; }
    public required string CustomerFullName { get; init; }
    public required string OrderStatusName { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required IReadOnlyList<OrderItemDto> Items { get; init; }
    public decimal TotalAmount => Items.Sum(i => i.LineTotal);
}
