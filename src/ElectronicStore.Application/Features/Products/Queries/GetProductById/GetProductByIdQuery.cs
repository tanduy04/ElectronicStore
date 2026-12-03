using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(int ProductId) : IRequest<Result<ProductResponse>>;
