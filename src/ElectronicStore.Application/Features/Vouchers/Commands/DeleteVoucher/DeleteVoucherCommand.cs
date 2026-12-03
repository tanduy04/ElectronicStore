using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Vouchers.Commands.DeleteVoucher;

/// <summary>Moves an unused voucher to the recycle bin; vouchers already on orders stay.</summary>
public sealed record DeleteVoucherCommand(int VoucherId) : IRequest<Result>;
