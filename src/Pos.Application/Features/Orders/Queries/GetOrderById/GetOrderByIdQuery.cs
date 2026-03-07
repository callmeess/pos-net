using Pos.Application.Abstractions.Messaging;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Orders.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;
