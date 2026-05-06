namespace CrudTest.Application.Models;

public sealed class UpdateOrderStatusDto
{
    public int OrderId { get; set; }
    public required int OrderStatusId { get; init; }
}
