using Pos.Application.Abstractions.Messaging;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Orders.Queries.GetOrders;

public sealed record GetOrdersQuery : IRequest<IReadOnlyList<OrderDto>>;
