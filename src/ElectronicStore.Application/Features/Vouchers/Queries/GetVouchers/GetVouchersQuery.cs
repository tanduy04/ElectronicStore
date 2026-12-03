using MediatR;

namespace ElectronicStore.Application.Features.Vouchers.Queries.GetVouchers;

public sealed record GetVouchersQuery : IRequest<IReadOnlyList<VoucherResponse>>;
