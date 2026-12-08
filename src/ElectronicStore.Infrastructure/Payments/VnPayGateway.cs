using System.Globalization;
using ElectronicStore.Application.Abstractions.Payments;
using ElectronicStore.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Payments;

internal sealed class VnPayGateway(IOptions<VnPaySettings> options) : IPaymentGateway
{
    private const string SuccessCode = "00";
    private readonly VnPaySettings _settings = options.Value;

    public string CreatePaymentUrl(string orderCode, decimal amount, string clientIp, DateTime localNow)
    {
        var fields = new Dictionary<string, string>
        {
            ["vnp_Version"] = "2.1.0",
            ["vnp_Command"] = "pay",
            ["vnp_TmnCode"] = _settings.TmnCode,
            // VNPay counts in hundredths of a dong.
            ["vnp_Amount"] = ((long)(amount * 100)).ToString(CultureInfo.InvariantCulture),
            ["vnp_CreateDate"] = localNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture),
            ["vnp_CurrCode"] = "VND",
            ["vnp_IpAddr"] = clientIp,
            ["vnp_Locale"] = "vn",
            ["vnp_OrderInfo"] = "Thanh toan don hang",
            ["vnp_OrderType"] = "other",
            ["vnp_ReturnUrl"] = _settings.ReturnUrl,
            ["vnp_TxnRef"] = orderCode
        };

        return VnPaySignature.SignedUrl(_settings.Url, fields, _settings.HashSecret);
    }

    public PaymentCallback ReadCallback(IReadOnlyDictionary<string, string> query) => new(
        HasSignature: query.ContainsKey(VnPaySignature.HashField),
        IsSignatureValid: VnPaySignature.IsValid(query, _settings.HashSecret),
        OrderCode: query.GetValueOrDefault("vnp_TxnRef", string.Empty),
        IsSuccessful: query.GetValueOrDefault("vnp_ResponseCode") == SuccessCode,
        TransactionCode: query.GetValueOrDefault("vnp_TransactionNo"));
}
