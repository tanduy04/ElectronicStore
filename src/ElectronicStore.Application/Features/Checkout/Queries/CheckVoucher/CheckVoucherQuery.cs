using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Vouchers;
using MediatR;

namespace ElectronicStore.Application.Features.Checkout.Queries.CheckVoucher;

/// <summary>Whether the caller can use a voucher now, and what it gives.</summary>
public sealed record CheckVoucherQuery(string VoucherCode) : IRequest<Result<VoucherResponse>>;
