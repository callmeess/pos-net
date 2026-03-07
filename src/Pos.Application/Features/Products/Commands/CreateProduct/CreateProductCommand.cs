using Pos.Application.Abstractions.Messaging;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Barcode,
    decimal CostPrice,
    decimal SellPrice,
    int StockQty,
    int MinStock) : IRequest<ProductDto>;
