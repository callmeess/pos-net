using Pos.Domain.Enums;

namespace Pos.Application.DTOs;

public sealed record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice, decimal SubTotal);

public sealed record OrderDto(
    Guid Id,
    Guid UserId,
    OrderStatus Status,
    PaymentType PaymentType,
    decimal Tax,
    decimal Discount,
    decimal Total,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemDto> Items);
