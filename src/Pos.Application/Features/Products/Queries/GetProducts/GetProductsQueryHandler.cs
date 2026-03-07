using Pos.Application.Abstractions.Messaging;
using Pos.Application.Abstractions.Persistence;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Products.Queries.GetProducts;

public sealed class GetProductsQueryHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await productRepository.ListAsync(cancellationToken);
        return products
            .Select(p => new ProductDto(
                p.Id,
                p.Name,
                p.Barcode,
                p.CostPrice,
                p.SellPrice,
                p.StockQty,
                p.MinStock,
                p.IsLowStock))
            .ToList();
    }
}
