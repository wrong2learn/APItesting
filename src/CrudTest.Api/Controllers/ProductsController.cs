using CrudTest.Api.Contracts;
using CrudTest.Application.Models;
using CrudTest.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrudTest.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetPaged(
        [FromQuery] ProductsPagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _productService.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        var response = ApiResponse<PagedResult<ProductDto>>.Ok(
            result,
            "Products retrieved successfully",
            HttpContext.TraceIdentifier);

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return NotFound();

        return Ok(ApiResponse<ProductDto>.Ok(product, "Product retrieved successfully", HttpContext.TraceIdentifier));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<int>>> Create(CreateProductDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Price <= 0 || request.CategoryId <= 0)
            return BadRequest(ApiResponse<int>.Error("Name, Price, and CategoryId are required and must be valid", HttpContext.TraceIdentifier));

        var productId = await _productService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = productId }, 
            ApiResponse<int>.Ok(productId, "Product created successfully", HttpContext.TraceIdentifier));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<bool>>> Update(int id, UpdateProductDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Price <= 0 || request.CategoryId <= 0)
            return BadRequest(ApiResponse<bool>.Error("Name, Price, and CategoryId are required and must be valid", HttpContext.TraceIdentifier));

        request.ProductId = id;
        var result = await _productService.UpdateAsync(request, cancellationToken);

        if (!result)
            return NotFound(ApiResponse<bool>.Error("Product not found", HttpContext.TraceIdentifier));

        return Ok(ApiResponse<bool>.Ok(result, "Product updated successfully", HttpContext.TraceIdentifier));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.DeleteAsync(id, cancellationToken);

        if (!result)
            return NotFound(ApiResponse<bool>.Error("Product not found", HttpContext.TraceIdentifier));

        return Ok(ApiResponse<bool>.Ok(result, "Product deleted successfully", HttpContext.TraceIdentifier));
    }
}