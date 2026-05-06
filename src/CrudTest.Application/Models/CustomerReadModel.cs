namespace CrudTest.Application.Models;

public sealed class CustomerReadModel
{
    public required int CustomerId { get; init; }
    public required string Email { get; init; }
    public required string FullName { get; init; }
}
