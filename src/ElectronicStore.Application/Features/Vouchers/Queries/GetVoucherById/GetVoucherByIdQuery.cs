using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Vouchers.Queries.GetVoucherById;

public sealed record GetVoucherByIdQuery(int VoucherId) : IRequest<Result<VoucherResponse>>;
