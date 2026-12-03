using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Queries.GetProductStock;

public sealed record GetProductStockQuery(int ProductId) : IRequest<Result<ProductStockResponse>>;
