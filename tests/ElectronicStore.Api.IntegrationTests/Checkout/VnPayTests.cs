using System.Net;
using System.Net.Http.Json;
using System.Web;
using ElectronicStore.Api.Helper;
using ElectronicStore.Api.Data.Enums;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Checkout;

public class VnPayTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static object Shipping(string? voucherCode = null, bool usePoint = false) => new
    {
        fullName = "Nguyen Van A",
        phoneNumber = "0901234567",
        address = "1 Le Loi, HCMC",
        voucherCode,
        usePoint
    };

    /// <summary>Builds the query VNPay sends back, signed with the given secret.</summary>
    private static string CallbackUrl(string orderCode, string responseCode = "00", string secret = ApiFactory.VnPayHashSecret)
    {
        var vnpay = new VnPayLibrary();
        vnpay.AddRequestData("vnp_TxnRef", orderCode);
        vnpay.AddRequestData("vnp_ResponseCode", responseCode);
        vnpay.AddRequestData("vnp_TransactionNo", "14000001");
        vnpay.AddRequestData("vnp_Amount", "100000000");
        vnpay.AddRequestData("vnp_TmnCode", ApiFactory.VnPayTmnCode);
        return vnpay.CreateRequestUrl("api/Checkout/VnPayReturn", secret);
    }

    private async Task<string> PlaceVnPayOrderAsync(HttpClient client, string? voucherCode = null, bool usePoint = false)
    {
        var body = await ReadJsonAsync(await client.PostAsJsonAsync("api/Checkout/CreateVnPayPayment", Shipping(voucherCode, usePoint)));
        var query = HttpUtility.ParseQueryString(new Uri(body.GetProperty("paymentUrl").GetString()!).Query);
        return query["vnp_TxnRef"]!;
    }

    [Fact]
    public async Task Create_payment_reserves_stock_clears_cart_and_returns_signed_url()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(sellPrice: 1_500_000, stock: 4);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Checkout/CreateVnPayPayment", Shipping());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var url = new Uri((await ReadJsonAsync(response)).GetProperty("paymentUrl").GetString()!);
        var query = HttpUtility.ParseQueryString(url.Query);
        Assert.Equal("sandbox.vnpayment.vn", url.Host);
        Assert.Equal("300000000", query["vnp_Amount"]);
        Assert.Equal(ApiFactory.VnPayTmnCode, query["vnp_TmnCode"]);
        Assert.False(string.IsNullOrEmpty(query["vnp_SecureHash"]));

        var orderCode = query["vnp_TxnRef"]!;
        await WithDbAsync(async db =>
        {
            var order = await db.Orders.SingleAsync(o => o.OrderCode == orderCode);
            Assert.Equal(OrderStatus.Pending, order.Status);
            Assert.Equal(PaymentMethod.VNPay, order.PaymentMethod);
            Assert.Equal(3_000_000, order.TotalAmount);
            Assert.False(await db.Payments.AnyAsync(p => p.OrderCode == orderCode));
            Assert.Equal(2, (await db.Products.FindAsync(product.ProductId))!.StockQuantity);
            Assert.False(await db.Carts.AnyAsync(c => c.CartId == account.AccountId));
        });
    }

    [Fact]
    public async Task Points_without_voucher_are_consumed_but_not_discounted()
    {
        // Current behaviour (bug): the discount is only subtracted inside the voucher branch,
        // and VNPay values a point at 1,000 while COD values it at 10,000.
        var (account, customer) = await Data.CustomerAsync(point: 20);
        var product = await Data.ProductAsync(sellPrice: 1_000_000);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var orderCode = await PlaceVnPayOrderAsync(client, usePoint: true);

        await WithDbAsync(async db =>
        {
            var order = await db.Orders.SingleAsync(o => o.OrderCode == orderCode);
            Assert.Equal(1_000_000, order.TotalAmount);
            Assert.Equal(20_000, order.DiscountPoint);
            Assert.Equal(0, (await db.Customers.FindAsync(customer.CustomerId))!.Point);
        });
    }

    [Fact]
    public async Task Points_with_voucher_are_both_discounted()
    {
        var (account, _) = await Data.CustomerAsync(point: 20);
        var product = await Data.ProductAsync(sellPrice: 1_000_000);
        await Data.VoucherAsync("VNP50K", "amount", 50_000);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var orderCode = await PlaceVnPayOrderAsync(client, "VNP50K", usePoint: true);

        Assert.Equal(930_000, await WithDbAsync(db => db.Orders.Where(o => o.OrderCode == orderCode).Select(o => o.TotalAmount).SingleAsync()));
    }

    [Fact]
    public async Task Only_customers_can_create_vnpay_payment()
    {
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var response = await client.PostAsJsonAsync("api/Checkout/CreateVnPayPayment", Shipping());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Successful_callback_records_paid_payment_and_sends_email()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var orderCode = await PlaceVnPayOrderAsync(await LoginAsync(account));

        var response = await Client.GetAsync(CallbackUrl(orderCode));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await WithDbAsync(async db =>
        {
            var payment = await db.Payments.SingleAsync(p => p.OrderCode == orderCode);
            Assert.Equal(PaymentStatus.Paid, payment.Status);
            Assert.Equal(PaymentMethod.VNPay, payment.Method);
            Assert.Equal("14000001", payment.TransactionCode);
            Assert.Equal(OrderStatus.Pending, (await db.Orders.SingleAsync(o => o.OrderCode == orderCode)).Status);
        });
        Assert.Contains(Factory.Emails.Sent, e => e.Kind == "OrderCreated" && e.Detail == orderCode);
    }

    [Fact]
    public async Task Repeated_callback_records_a_second_payment()
    {
        // Current behaviour (bug): the callback is not idempotent.
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var orderCode = await PlaceVnPayOrderAsync(await LoginAsync(account));

        await Client.GetAsync(CallbackUrl(orderCode));
        await Client.GetAsync(CallbackUrl(orderCode));

        Assert.Equal(2, await WithDbAsync(db => db.Payments.CountAsync(p => p.OrderCode == orderCode)));
    }

    [Fact]
    public async Task Callback_with_bad_signature_marks_order_unpaid_and_keeps_stock_reserved()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 5);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var orderCode = await PlaceVnPayOrderAsync(await LoginAsync(account));

        var response = await Client.GetAsync(CallbackUrl(orderCode, secret: "WRONGSECRET"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await WithDbAsync(async db =>
        {
            Assert.Equal(OrderStatus.UnPaid, (await db.Orders.SingleAsync(o => o.OrderCode == orderCode)).Status);
            Assert.False(await db.Payments.AnyAsync(p => p.OrderCode == orderCode));
            Assert.Equal(3, (await db.Products.FindAsync(product.ProductId))!.StockQuantity);
        });
    }

    [Fact]
    public async Task Callback_with_failed_response_code_marks_order_unpaid()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var orderCode = await PlaceVnPayOrderAsync(await LoginAsync(account));

        var response = await Client.GetAsync(CallbackUrl(orderCode, responseCode: "24"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(OrderStatus.UnPaid, await WithDbAsync(db => db.Orders.Where(o => o.OrderCode == orderCode).Select(o => o.Status).SingleAsync()));
    }

    [Fact]
    public async Task Callback_without_signature_or_for_unknown_order_is_rejected()
    {
        var missingSignature = await Client.GetAsync("api/Checkout/VnPayReturn?vnp_TxnRef=X&vnp_ResponseCode=00");
        var unknownOrder = await Client.GetAsync(CallbackUrl("NOSUCHORDER"));

        Assert.Equal(HttpStatusCode.BadRequest, missingSignature.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownOrder.StatusCode);
    }
}
