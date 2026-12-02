using System.Net;
using System.Net.Http.Json;
using System.Web;
using ElectronicStore.Api.Data.Enums;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Checkout;

public class GuestCheckoutTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static object Request(string phone, string method, params (int ProductId, int Quantity)[] items) => new
    {
        fullName = "Guest Buyer",
        phoneNumber = phone,
        address = "2 Nguyen Hue, HCMC",
        method,
        products = items.Select(i => new { productId = i.ProductId, quantity = i.Quantity })
    };

    [Fact]
    public async Task Guest_cod_order_creates_customer_without_account()
    {
        var product = await Data.ProductAsync(sellPrice: 2_000_000, stock: 3);

        var response = await Client.PostAsJsonAsync("api/Checkout/Payment-without-login",
            Request("0977000111", "COD", (product.ProductId, 2)));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var orderCode = (await ReadJsonAsync(response)).GetProperty("orderCode").GetString();
        await WithDbAsync(async db =>
        {
            var customer = await db.Customers.SingleAsync(c => c.Phone == "0977000111");
            Assert.Null(customer.AccountId);
            var order = await db.Orders.SingleAsync(o => o.OrderCode == orderCode);
            Assert.Equal(customer.CustomerId, order.CustomerId);
            Assert.Equal(4_000_000, order.TotalAmount);
            Assert.Equal(PaymentStatus.UnPaid, (await db.Payments.SingleAsync(p => p.OrderCode == orderCode)).Status);
            Assert.Equal(1, (await db.Products.FindAsync(product.ProductId))!.StockQuantity);
        });
        Assert.Empty(Factory.Emails.Sent);
    }

    [Fact]
    public async Task Guest_order_reuses_existing_customer_with_same_phone()
    {
        var (_, customer) = await Data.CustomerAsync(phone: "0977000222");
        var product = await Data.ProductAsync();

        var response = await Client.PostAsJsonAsync("api/Checkout/Payment-without-login",
            Request("0977000222", "COD", (product.ProductId, 1)));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, await WithDbAsync(db => db.Customers.CountAsync(c => c.Phone == "0977000222")));
        Assert.Equal(customer.CustomerId, await WithDbAsync(db => db.Orders.Select(o => o.CustomerId).SingleAsync()));
        // Current behaviour (bug): Account is never loaded here, so no confirmation email is sent
        // even when the phone belongs to a registered customer.
        Assert.Empty(Factory.Emails.Sent);
    }

    [Fact]
    public async Task Guest_vnpay_order_returns_payment_url()
    {
        var product = await Data.ProductAsync(sellPrice: 1_000_000);

        var response = await Client.PostAsJsonAsync("api/Checkout/Payment-without-login",
            Request("0977000333", "VNPAY", (product.ProductId, 1)));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var url = new Uri((await ReadJsonAsync(response)).GetProperty("paymentUrl").GetString()!);
        var orderCode = HttpUtility.ParseQueryString(url.Query)["vnp_TxnRef"];
        Assert.Equal(PaymentMethod.VNPay, await WithDbAsync(db => db.Orders.Where(o => o.OrderCode == orderCode).Select(o => o.PaymentMethod).SingleAsync()));
    }

    [Fact]
    public async Task Guest_order_with_unknown_method_returns_400()
    {
        var product = await Data.ProductAsync();

        var response = await Client.PostAsJsonAsync("api/Checkout/Payment-without-login",
            Request("0977000444", "CASH", (product.ProductId, 1)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Guest_order_out_of_stock_returns_400()
    {
        var product = await Data.ProductAsync(stock: 1);

        var response = await Client.PostAsJsonAsync("api/Checkout/Payment-without-login",
            Request("0977000555", "COD", (product.ProductId, 2)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, await WithDbAsync(db => db.Orders.CountAsync()));
    }
}
