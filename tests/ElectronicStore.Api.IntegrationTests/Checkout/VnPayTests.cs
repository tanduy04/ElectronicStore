using System.Net;
using System.Net.Http.Json;
using System.Web;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Enums;
using ElectronicStore.Infrastructure.Payments;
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
    private static string CallbackUrl(string orderCode, string responseCode = "00", string secret = ApiFactory.VnPayHashSecret) =>
        VnPaySignature.SignedUrl("api/Checkout/VnPayReturn", new Dictionary<string, string>
        {
            ["vnp_TxnRef"] = orderCode,
            ["vnp_ResponseCode"] = responseCode,
            ["vnp_TransactionNo"] = "14000001",
            ["vnp_Amount"] = "100000000",
            ["vnp_TmnCode"] = ApiFactory.VnPayTmnCode
        }, secret);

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
    public async Task Points_without_voucher_are_discounted_at_10000_each()
    {
        var (account, customer) = await Data.CustomerAsync(point: 20);
        var product = await Data.ProductAsync(sellPrice: 1_000_000);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var orderCode = await PlaceVnPayOrderAsync(client, usePoint: true);

        await WithDbAsync(async db =>
        {
            var order = await db.Orders.SingleAsync(o => o.OrderCode == orderCode);
            Assert.Equal(800_000, order.TotalAmount);
            Assert.Equal(200_000, order.DiscountPoint);
            Assert.Equal(20, order.PointsUsed);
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

        Assert.Equal(750_000, await WithDbAsync(db => db.Orders.Where(o => o.OrderCode == orderCode).Select(o => o.TotalAmount).SingleAsync()));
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
        await Factory.ProcessOutboxAsync();
        Assert.Contains(Factory.Emails.Sent, e => e.Kind == "OrderCreated" && e.Detail == orderCode);
    }

    [Fact]
    public async Task Repeated_callback_records_one_payment_and_one_email()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var orderCode = await PlaceVnPayOrderAsync(await LoginAsync(account));

        await Client.GetAsync(CallbackUrl(orderCode));
        var again = await Client.GetAsync(CallbackUrl(orderCode));

        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(1, await WithDbAsync(db => db.Payments.CountAsync(p => p.OrderCode == orderCode)));
        await Factory.ProcessOutboxAsync();
        Assert.Single(Factory.Emails.Sent, e => e.Kind == "OrderCreated");
    }

    [Fact]
    public async Task Callback_with_bad_signature_changes_nothing()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 5);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var orderCode = await PlaceVnPayOrderAsync(await LoginAsync(account));

        var response = await Client.GetAsync(CallbackUrl(orderCode, secret: "WRONGSECRET"));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Checkout.InvalidSignature");
        await WithDbAsync(async db =>
        {
            Assert.Equal(OrderStatus.Pending, (await db.Orders.SingleAsync(o => o.OrderCode == orderCode)).Status);
            Assert.False(await db.Payments.AnyAsync(p => p.OrderCode == orderCode));
            Assert.Equal(3, (await db.Products.FindAsync(product.ProductId))!.StockQuantity);
        });
    }

    [Fact]
    public async Task Failed_payment_marks_order_unpaid_and_gives_back_stock_points_and_voucher()
    {
        var (account, customer) = await Data.CustomerAsync(point: 3);
        var product = await Data.ProductAsync(stock: 5);
        await Data.VoucherAsync("BACK", "amount", 50_000, quantity: 1);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var orderCode = await PlaceVnPayOrderAsync(await LoginAsync(account), "BACK", usePoint: true);

        var response = await Client.GetAsync(CallbackUrl(orderCode, responseCode: "24"));
        await Client.GetAsync(CallbackUrl(orderCode, responseCode: "24"));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Checkout.PaymentFailed");
        await WithDbAsync(async db =>
        {
            Assert.Equal(OrderStatus.UnPaid, (await db.Orders.SingleAsync(o => o.OrderCode == orderCode)).Status);
            Assert.Equal(5, (await db.Products.FindAsync(product.ProductId))!.StockQuantity);
            Assert.Equal(3, (await db.Customers.FindAsync(customer.CustomerId))!.Point);
            Assert.Equal(1, await db.Vouchers.Where(v => v.VoucherCode == "BACK").Select(v => v.Quantity).SingleAsync());
        });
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
