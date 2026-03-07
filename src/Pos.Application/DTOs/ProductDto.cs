namespace Pos.Application.DTOs;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Barcode,
    decimal CostPrice,
    decimal SellPrice,
    int StockQty,
    int MinStock,
    bool IsLowStock);
