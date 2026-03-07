using Pos.Application.Abstractions.Messaging;
using Pos.Application.Abstractions.Persistence;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Orders.Queries.GetOrderById;

public sealed class GetOrderByIdQueryHandler(IOrderRepository orderRepository) : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(request.Id, cancellationToken);
        if (order is null)
        {
            throw new InvalidOperationException("Order was not found.");
        }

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
