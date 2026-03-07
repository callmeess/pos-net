using Pos.Application.Abstractions.Messaging;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsQuery : IRequest<IReadOnlyList<ProductDto>>;
