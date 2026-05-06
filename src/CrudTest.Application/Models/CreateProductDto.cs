namespace CrudTest.Application.Models;

public sealed class CreateProductDto
{
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public required int CategoryId { get; set; }
}
