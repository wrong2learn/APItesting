namespace CrudTest.Api.Contracts;

public sealed class ProductsPagedRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}
