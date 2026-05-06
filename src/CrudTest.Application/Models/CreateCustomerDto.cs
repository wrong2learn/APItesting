namespace CrudTest.Application.Models;

public sealed class CreateCustomerDto
{
    public required string Email { get; init; }
    public required string FullName { get; init; }
}
