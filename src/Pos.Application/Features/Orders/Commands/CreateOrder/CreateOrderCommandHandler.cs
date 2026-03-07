using Pos.Application.Abstractions.Messaging;
using Pos.Application.Abstractions.Persistence;
using Pos.Application.DTOs;
using Pos.Domain.Entities;

namespace Pos.Application.Features.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommandHandler(
    IUserRepository userRepository,
    IProductRepository productRepository,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOrderCommand, OrderDto>
{
    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken: cancellationToken);
        if (user is null)
        {
            throw new InvalidOperationException("Cannot create order. User was not found.");
        }

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await productRepository.GetByIdsAsync(productIds, asTracking: true, cancellationToken: cancellationToken);

        if (products.Count != productIds.Length)
        {
            var existingIds = products.Select(p => p.Id).ToHashSet();
            var missingIds = productIds.Where(id => !existingIds.Contains(id));
            throw new InvalidOperationException($"Cannot create order. Products not found: {string.Join(", ", missingIds)}");
        }

        var productsById = products.ToDictionary(p => p.Id);

        var order = new Order(request.UserId, request.PaymentType);

        foreach (var item in request.Items)
        {
            var product = productsById[item.ProductId];
            product.RemoveStock(item.Quantity);
            order.AddItem(product.Id, item.Quantity, product.SellPrice);
        }

        order.RecalculateTotals(request.Tax, request.Discount);
        order.MarkCompleted();

        await orderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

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
                .Select(i => new OrderItemDto(i.ProductId, i.Quantity, i.UnitPrice, i.SubTotal))
                .ToList());
    }
}
