using CrudTest.Api.Contracts;
using CrudTest.Application.Models;
using CrudTest.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrudTest.Api.Controllers;

// Order Service bounded context.
// In a real microservices setup this controller would be hosted in a separate "Order Service" deployable.
[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CustomerDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<CustomerDto>>>> GetPaged(
        [FromQuery] ProductsPagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _customerService.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        return Ok(ApiResponse<PagedResult<CustomerDto>>.Ok(
            result,
            "Customers retrieved successfully",
            HttpContext.TraceIdentifier));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CustomerDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetByIdAsync(id, cancellationToken);
        if (customer is null)
            return NotFound();

        return Ok(ApiResponse<CustomerDto>.Ok(customer, "Customer retrieved successfully", HttpContext.TraceIdentifier));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<int>>> Create(CreateCustomerDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest(ApiResponse<int>.Error("Email and FullName are required", HttpContext.TraceIdentifier));

        var customerId = await _customerService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = customerId }, 
            ApiResponse<int>.Ok(customerId, "Customer created successfully", HttpContext.TraceIdentifier));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<bool>>> Update(int id, UpdateCustomerDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest(ApiResponse<bool>.Error("Email and FullName are required", HttpContext.TraceIdentifier));

        request.CustomerId = id;
        var result = await _customerService.UpdateAsync(request, cancellationToken);

        if (!result)
            return NotFound(ApiResponse<bool>.Error("Customer not found", HttpContext.TraceIdentifier));

        return Ok(ApiResponse<bool>.Ok(result, "Customer updated successfully", HttpContext.TraceIdentifier));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _customerService.DeleteAsync(id, cancellationToken);

        if (!result)
            return NotFound(ApiResponse<bool>.Error("Customer not found", HttpContext.TraceIdentifier));

        return Ok(ApiResponse<bool>.Ok(result, "Customer deleted successfully", HttpContext.TraceIdentifier));
    }
}
