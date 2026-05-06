namespace CrudTest.Application.Models;

public sealed class UpdateProductDto
{
    public int ProductId { get; set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public required int CategoryId { get; set; }
}
