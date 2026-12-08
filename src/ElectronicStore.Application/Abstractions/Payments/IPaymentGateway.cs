namespace ElectronicStore.Application.Abstractions.Payments;

/// <summary>An online payment provider such as VNPay.</summary>
public interface IPaymentGateway
{
    /// <summary>Where to send the buyer to pay <paramref name="amount"/> for an order.</summary>
    string CreatePaymentUrl(string orderCode, decimal amount, string clientIp, DateTime localNow);

    /// <summary>Reads and checks what the provider sent back once the buyer paid, or gave up.</summary>
    PaymentCallback ReadCallback(IReadOnlyDictionary<string, string> query);
}

/// <param name="HasSignature">False when the request is not signed at all.</param>
/// <param name="IsSignatureValid">True only when the provider signed exactly these values.</param>
/// <param name="IsSuccessful">The provider reports the money as taken.</param>
public sealed record PaymentCallback(
    bool HasSignature, bool IsSignatureValid, string OrderCode, bool IsSuccessful, string? TransactionCode);
