using MediatR;

namespace ElectronicStore.Application.Features.Imports.Queries.GetImports;

/// <summary>All imports, newest first.</summary>
public sealed record GetImportsQuery : IRequest<IReadOnlyList<ImportResponse>>;
