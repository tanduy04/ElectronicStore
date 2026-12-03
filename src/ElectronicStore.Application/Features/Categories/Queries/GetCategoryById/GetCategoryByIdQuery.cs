using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Categories.Queries.GetCategoryById;

public sealed record GetCategoryByIdQuery(int CategoryId) : IRequest<Result<CategoryResponse>>;
