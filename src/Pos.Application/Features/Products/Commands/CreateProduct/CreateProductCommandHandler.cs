using Pos.Application.Abstractions.Messaging;
using Pos.Application.Abstractions.Persistence;
using Pos.Application.DTOs;
using Pos.Domain.Entities;

namespace Pos.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var existingProduct = await productRepository.GetByBarcodeAsync(request.Barcode, cancellationToken);
        if (existingProduct is not null)
        {
            throw new InvalidOperationException("A product with the same barcode already exists.");
        }

        var product = new Product(
            request.Name,
            request.Barcode,
            request.CostPrice,
            request.SellPrice,
            request.StockQty,
            request.MinStock);

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProductDto(
            product.Id,
            product.Name,
            product.Barcode,
            product.CostPrice,
            product.SellPrice,
            product.StockQty,
            product.MinStock,
            product.IsLowStock);
    }
}
