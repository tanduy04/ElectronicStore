using MediatR;

namespace ElectronicStore.Application.Features.Suppliers.Queries.GetSuppliers;

public sealed record GetSuppliersQuery : IRequest<IReadOnlyList<SupplierResponse>>;
