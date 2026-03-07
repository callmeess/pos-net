using Pos.Domain.Common;

namespace Pos.Domain.Entities;

public sealed class Product : Entity
{
    private Product()
    {
    }

    public Product(
        string name,
        string barcode,
        decimal costPrice,
        decimal sellPrice,
        int stockQty,
        int minStock)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name is required.", nameof(name)) : name.Trim();
        Barcode = string.IsNullOrWhiteSpace(barcode) ? throw new ArgumentException("Barcode is required.", nameof(barcode)) : barcode.Trim();

        if (costPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(costPrice), "Cost price must be greater than or equal to 0.");
        }

        if (sellPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sellPrice), "Sell price must be greater than 0.");
        }

        if (stockQty < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stockQty), "Stock quantity must be greater than or equal to 0.");
        }

        if (minStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minStock), "Minimum stock must be greater than or equal to 0.");
        }

        CostPrice = costPrice;
        SellPrice = sellPrice;
        StockQty = stockQty;
        MinStock = minStock;
    }

    public string Name { get; private set; } = string.Empty;
    public string Barcode { get; private set; } = string.Empty;
    public decimal CostPrice { get; private set; }
    public decimal SellPrice { get; private set; }
    public int StockQty { get; private set; }
    public int MinStock { get; private set; }

    public bool IsLowStock => StockQty <= MinStock;

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than 0.");
        }

        StockQty += quantity;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than 0.");
        }

        if (StockQty < quantity)
        {
            throw new InvalidOperationException($"Insufficient stock for product {Name}. Available: {StockQty}, requested: {quantity}.");
        }

        StockQty -= quantity;
    }
}
