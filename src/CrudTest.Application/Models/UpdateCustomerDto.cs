namespace CrudTest.Application.Models;

public sealed class UpdateCustomerDto
{
    public int CustomerId { get; set; }
    public required string Email { get; init; }
    public required string FullName { get; init; }
}
