using CrudTest.Api.Contracts;
using CrudTest.Application.Models;
using CrudTest.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrudTest.Api.Controllers;

// Order Service bounded context.
// In a real microservices setup this controller would be hosted in a separate "Order Service" deployable.
[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<OrderSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderSummaryDto>>>> GetPaged(
        [FromQuery] ProductsPagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        return Ok(ApiResponse<PagedResult<OrderSummaryDto>>.Ok(
            result,
            "Orders retrieved successfully",
            HttpContext.TraceIdentifier));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderDetailDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetByIdAsync(id, cancellationToken);
        if (order is null)
            return NotFound();

        return Ok(ApiResponse<OrderDetailDto>.Ok(order, "Order retrieved successfully", HttpContext.TraceIdentifier));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<int>>> Create(CreateOrderDto request, CancellationToken cancellationToken)
    {
        if (request.CustomerId <= 0 || request.OrderStatusId <= 0)
            return BadRequest(ApiResponse<int>.Error("CustomerId and OrderStatusId must be valid", HttpContext.TraceIdentifier));

        var orderId = await _orderService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = orderId }, 
            ApiResponse<int>.Ok(orderId, "Order created successfully", HttpContext.TraceIdentifier));
    }

    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(int id, UpdateOrderStatusDto request, CancellationToken cancellationToken)
    {
        if (request.OrderStatusId <= 0)
            return BadRequest(ApiResponse<bool>.Error("OrderStatusId must be valid", HttpContext.TraceIdentifier));

        request.OrderId = id;
        var result = await _orderService.UpdateStatusAsync(request, cancellationToken);

        if (!result)
            return NotFound(ApiResponse<bool>.Error("Order not found", HttpContext.TraceIdentifier));

        return Ok(ApiResponse<bool>.Ok(result, "Order status updated successfully", HttpContext.TraceIdentifier));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _orderService.DeleteAsync(id, cancellationToken);

        if (!result)
            return NotFound(ApiResponse<bool>.Error("Order not found", HttpContext.TraceIdentifier));

        return Ok(ApiResponse<bool>.Ok(result, "Order deleted successfully", HttpContext.TraceIdentifier));
    }
}
