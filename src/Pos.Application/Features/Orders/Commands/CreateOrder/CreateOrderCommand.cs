using Pos.Application.Abstractions.Messaging;
using Pos.Application.DTOs;
using Pos.Domain.Enums;

namespace Pos.Application.Features.Orders.Commands.CreateOrder;

public sealed record CreateOrderItemModel(Guid ProductId, int Quantity);

public sealed record CreateOrderCommand(
    Guid UserId,
    PaymentType PaymentType,
    decimal Tax,
    decimal Discount,
    IReadOnlyList<CreateOrderItemModel> Items) : IRequest<OrderDto>;
