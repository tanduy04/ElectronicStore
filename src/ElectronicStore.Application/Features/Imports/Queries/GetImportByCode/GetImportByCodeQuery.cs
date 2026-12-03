using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Imports.Queries.GetImportByCode;

public sealed record GetImportByCodeQuery(string ImportCode) : IRequest<Result<ImportResponse>>;
