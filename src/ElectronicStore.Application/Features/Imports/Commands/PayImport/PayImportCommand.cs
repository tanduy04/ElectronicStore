using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Imports.Commands.PayImport;

/// <summary>Records that a delivered import has been paid to the supplier.</summary>
public sealed record PayImportCommand(int ImportId) : IRequest<Result>;
