using Pos.Domain.Common;
using Pos.Domain.Enums;

namespace Pos.Domain.Entities;

public sealed class Order : Entity
{
    private Order()
    {
    }

    public Order(Guid userId, PaymentType paymentType)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        UserId = userId;
        PaymentType = paymentType;
        Status = OrderStatus.Pending;
    }

    public Guid UserId { get; private set; }
    public PaymentType PaymentType { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal Tax { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Total { get; private set; }

    public List<OrderItem> Items { get; private set; } = [];

    public void AddItem(Guid productId, int quantity, decimal unitPrice)
    {
        Items.Add(new OrderItem(productId, quantity, unitPrice));
    }

    public void RecalculateTotals(decimal tax, decimal discount)
    {
        if (tax < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tax), "Tax cannot be negative.");
        }

        if (discount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(discount), "Discount cannot be negative.");
        }

        var subtotal = Items.Sum(i => i.SubTotal);
        var totalBeforeClamp = subtotal + tax - discount;

        Tax = tax;
        Discount = discount;
        Total = totalBeforeClamp < 0 ? 0 : totalBeforeClamp;
    }

    public void MarkCompleted()
    {
        Status = OrderStatus.Completed;
    }
}
