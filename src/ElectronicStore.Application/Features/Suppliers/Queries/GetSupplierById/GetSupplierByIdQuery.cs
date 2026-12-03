using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Suppliers.Queries.GetSupplierById;

public sealed record GetSupplierByIdQuery(int SupplierId) : IRequest<Result<SupplierResponse>>;
