using Pos.Application.Abstractions.Messaging;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
