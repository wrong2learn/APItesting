using CrudTest.Application.Abstractions;
using CrudTest.Application.Models;

namespace CrudTest.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<PagedResult<OrderSummaryDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var normalizedPageNumber = pageNumber <= 0 ? 1 : pageNumber;
        var normalizedPageSize = pageSize <= 0 || pageSize > 100 ? 10 : pageSize;

        var (items, totalItems) = await _orderRepository.GetPagedOrdersAsync(normalizedPageNumber, normalizedPageSize, cancellationToken);

        return new PagedResult<OrderSummaryDto>
        {
            Items = items.Select(x => new OrderSummaryDto
            {
                OrderId = x.OrderId,
                CustomerFullName = x.CustomerFullName,
                OrderStatusName = x.OrderStatusName,
                CreatedAtUtc = x.CreatedAtUtc,
                ItemCount = x.ItemCount,
                TotalAmount = x.TotalAmount
            }).ToList(),
            PageNumber = normalizedPageNumber,
            PageSize = normalizedPageSize,
            TotalItems = totalItems
        };
    }

    public async Task<OrderDetailDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var readModel = await _orderRepository.GetOrderByIdAsync(orderId, cancellationToken);
        if (readModel is null)
            return null;

        return new OrderDetailDto
        {
            OrderId = readModel.OrderId,
            CustomerFullName = readModel.CustomerFullName,
            OrderStatusName = readModel.OrderStatusName,
            CreatedAtUtc = readModel.CreatedAtUtc,
            Items = readModel.Items.Select(i => new OrderItemDto
            {
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
    }

    public async Task<int> CreateAsync(CreateOrderDto command, CancellationToken cancellationToken = default)
    {
        return await _orderRepository.CreateOrderAsync(command.CustomerId, command.OrderStatusId, cancellationToken);
    }

    public async Task<bool> UpdateStatusAsync(UpdateOrderStatusDto command, CancellationToken cancellationToken = default)
    {
        return await _orderRepository.UpdateOrderStatusAsync(command.OrderId, command.OrderStatusId, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await _orderRepository.DeleteOrderAsync(orderId, cancellationToken);
    }
}
