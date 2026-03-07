using Pos.Application.Abstractions.Messaging;
using Pos.Application.Abstractions.Persistence;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Orders.Queries.GetOrders;

public sealed class GetOrdersQueryHandler(IOrderRepository orderRepository)
    : IRequestHandler<GetOrdersQuery, IReadOnlyList<OrderDto>>
{
    public async Task<IReadOnlyList<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await orderRepository.ListAsync(cancellationToken);
        return orders.Select(MapOrder).ToList();
    }

    private static OrderDto MapOrder(Domain.Entities.Order order)
    {
        return new OrderDto(
            order.Id,
            order.UserId,
            order.Status,
            order.PaymentType,
            order.Tax,
            order.Discount,
            order.Total,
            order.CreatedAt,
            order.Items
                .Select(item => new OrderItemDto(item.ProductId, item.Quantity, item.UnitPrice, item.SubTotal))
                .ToList());
    }
}
