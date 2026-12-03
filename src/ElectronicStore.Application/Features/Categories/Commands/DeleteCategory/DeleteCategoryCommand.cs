using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Categories.Commands.DeleteCategory;

/// <summary>Soft delete; the picture is kept so the category can be restored.</summary>
public sealed record DeleteCategoryCommand(int CategoryId) : IRequest<Result>;
