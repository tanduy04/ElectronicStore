using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Imports.Commands.CreateImport;

/// <summary>Records a pending, unpaid purchase from a supplier, priced at each product's cost price.</summary>
public sealed record CreateImportCommand(int SupplierId, string? Note, IReadOnlyList<ImportLineInput>? ImportDetails)
    : IRequest<Result>;
