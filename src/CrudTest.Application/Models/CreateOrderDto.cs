namespace CrudTest.Application.Models;

public sealed class CreateOrderDto
{
    public required int CustomerId { get; init; }
    public required int OrderStatusId { get; init; }
}
