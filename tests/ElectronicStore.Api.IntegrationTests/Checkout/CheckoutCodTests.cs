using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Checkout;

public class CheckoutCodTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static object Shipping(string? voucherCode = null, bool usePoint = false) => new
    {
        fullName = "Nguyen Van A",
        phoneNumber = "0901234567",
        address = "1 Le Loi, HCMC",
        voucherCode,
        usePoint
    };

    [Fact]
    public async Task Cod_checkout_creates_order_payment_and_details_then_clears_cart()
    {
        var (account, customer) = await Data.CustomerAsync();
        var tv = await Data.ProductAsync(sellPrice: 10_000_000, stock: 5);
        var fan = await Data.ProductAsync(sellPrice: 500_000, stock: 5);
        await Data.CartItemAsync(account.AccountId, tv.ProductId, 1);
        await Data.CartItemAsync(account.AccountId, fan.ProductId, 2);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Checkout/cod", Shipping());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadJsonAsync(response);
        var orderCode = body.GetProperty("orderCode").GetString()!;
        Assert.Equal(DateTime.Now.ToString("ddMMyyyy") + "1001", orderCode);
        Assert.Equal(11_000_000, body.GetProperty("total").GetDecimal());

        await WithDbAsync(async db =>
        {
            var order = await db.Orders.Include(o => o.OrderDetails).SingleAsync(o => o.OrderCode == orderCode);
            Assert.Equal(customer.CustomerId, order.CustomerId);
            Assert.Equal(OrderStatus.Pending, order.Status);
            Assert.Equal(PaymentMethod.COD, order.PaymentMethod);
            Assert.Equal(11_000_000, order.TotalAmount);
            Assert.Equal(2, order.OrderDetails.Count);

            var payment = await db.Payments.SingleAsync(p => p.OrderCode == orderCode);
            Assert.Equal(PaymentStatus.UnPaid, payment.Status);
            Assert.Equal(PaymentMethod.COD, payment.Method);
            Assert.Equal(11_000_000, payment.Amount);

            Assert.Equal(4, (await db.Products.FindAsync(tv.ProductId))!.StockQuantity);
            Assert.Equal(3, (await db.Products.FindAsync(fan.ProductId))!.StockQuantity);
            Assert.False(await db.Carts.AnyAsync(c => c.CartId == account.AccountId));
        });

        await Factory.ProcessOutboxAsync();
        Assert.Contains(Factory.Emails.Sent, e => e.Kind == "OrderCreated" && e.To == account.Email && e.Detail == orderCode);
    }

    [Fact]
    public async Task Second_order_of_the_day_increments_order_code()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 5);
        var client = await LoginAsync(account);

        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        await client.PostAsJsonAsync("api/Checkout/cod", Shipping());
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var second = await ReadJsonAsync(await client.PostAsJsonAsync("api/Checkout/cod", Shipping()));

        Assert.Equal(DateTime.Now.ToString("ddMMyyyy") + "1002", second.GetProperty("orderCode").GetString());
    }

    [Fact]
    public async Task Empty_cart_returns_400()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Checkout/cod", Shipping());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Empty cart", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Out_of_stock_returns_400_and_changes_nothing()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 1);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Checkout/cod", Shipping());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("out of stock", await response.Content.ReadAsStringAsync());
        Assert.Equal(0, await WithDbAsync(db => db.Orders.CountAsync()));
        Assert.Equal(1, await WithDbAsync(async db => (await db.Products.FindAsync(product.ProductId))!.StockQuantity));
    }

    [Fact]
    public async Task Invalid_phone_number_returns_400()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Checkout/cod",
            new { fullName = "A", phoneNumber = "12345", address = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Amount_voucher_is_subtracted_and_one_voucher_is_used_up()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(sellPrice: 2_000_000);
        await Data.VoucherAsync("GIAM100K", "amount", 100_000, quantity: 3);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var body = await ReadJsonAsync(await client.PostAsJsonAsync("api/Checkout/cod", Shipping("GIAM100K")));

        Assert.Equal(1_900_000, body.GetProperty("total").GetDecimal());
        Assert.Equal(100_000, body.GetProperty("discountVoucher").GetDecimal());
        Assert.Equal(2, await WithDbAsync(db => db.Vouchers.Where(v => v.VoucherCode == "GIAM100K").Select(v => v.Quantity).SingleAsync()));
    }

    [Fact]
    public async Task Percent_voucher_is_applied_to_cart_total()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(sellPrice: 2_000_000);
        await Data.VoucherAsync("GIAM10", "percent", 10);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var client = await LoginAsync(account);

        var body = await ReadJsonAsync(await client.PostAsJsonAsync("api/Checkout/cod", Shipping("GIAM10")));

        Assert.Equal(400_000, body.GetProperty("discountVoucher").GetDecimal());
        Assert.Equal(3_600_000, body.GetProperty("total").GetDecimal());
    }

    [Fact]
    public async Task Same_voucher_cannot_be_used_twice_by_one_customer()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 5);
        await Data.VoucherAsync("ONCE");
        var client = await LoginAsync(account);

        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var first = await client.PostAsJsonAsync("api/Checkout/cod", Shipping("ONCE"));
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var second = await client.PostAsJsonAsync("api/Checkout/cod", Shipping("ONCE"));

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
        Assert.Contains("You have used this voucher", await second.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Expired_voucher_returns_400()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.VoucherAsync("OLD", start: DateTime.Now.AddDays(-10), end: DateTime.Now.AddDays(-1));
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Checkout/cod", Shipping("OLD"));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Checkout.VoucherExpired");
    }

    [Fact]
    public async Task Using_points_converts_each_point_to_10000_and_resets_points()
    {
        var (account, customer) = await Data.CustomerAsync(point: 15);
        var product = await Data.ProductAsync(sellPrice: 1_000_000);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var body = await ReadJsonAsync(await client.PostAsJsonAsync("api/Checkout/cod", Shipping(usePoint: true)));

        Assert.Equal(150_000, body.GetProperty("discountPoint").GetDecimal());
        Assert.Equal(850_000, body.GetProperty("total").GetDecimal());
        Assert.Equal(0, await WithDbAsync(async db => (await db.Customers.FindAsync(customer.CustomerId))!.Point));
        Assert.Equal(15, await WithDbAsync(db => db.Orders.Select(o => o.PointsUsed).SingleAsync()));
    }

    [Fact]
    public async Task Using_points_without_points_returns_400()
    {
        var (account, _) = await Data.CustomerAsync(point: 0);
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Checkout/cod", Shipping(usePoint: true));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("You have no points to use", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Flash_sale_price_is_charged_and_flash_sale_stock_is_reduced()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(sellPrice: 1_000_000, stock: 10);
        var item = await Data.FlashSaleAsync(product.ProductId, salePrice: 700_000, quantity: 5);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var client = await LoginAsync(account);

        var body = await ReadJsonAsync(await client.PostAsJsonAsync("api/Checkout/cod", Shipping()));

        Assert.Equal(1_400_000, body.GetProperty("total").GetDecimal());
        Assert.Equal(3, await WithDbAsync(async db => (await db.FlashSaleItems.FindAsync(item.ItemId))!.Quantity));
    }

    [Fact]
    public async Task Flash_sale_is_ignored_when_cart_quantity_exceeds_sale_stock()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(sellPrice: 1_000_000, stock: 10);
        await Data.FlashSaleAsync(product.ProductId, salePrice: 700_000, quantity: 1);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var client = await LoginAsync(account);

        var body = await ReadJsonAsync(await client.PostAsJsonAsync("api/Checkout/cod", Shipping()));

        Assert.Equal(2_000_000, body.GetProperty("total").GetDecimal());
    }

    [Fact]
    public async Task Check_voucher_reports_validity()
    {
        var (account, _) = await Data.CustomerAsync();
        await Data.VoucherAsync("OK");
        await Data.VoucherAsync("EMPTY", quantity: 0);
        await Data.VoucherAsync("OFF", isActive: false);
        var client = await LoginAsync(account);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("api/Checkout/check-voucher/OK")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("api/Checkout/check-voucher/NOPE")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("api/Checkout/check-voucher/EMPTY")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("api/Checkout/check-voucher/OFF")).StatusCode);
    }

    [Fact]
    public async Task Only_customers_check_out_their_cart()
    {
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var response = await client.PostAsJsonAsync("api/Checkout/cod", Shipping());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Voucher_of_a_cancelled_order_can_be_used_again()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 5);
        await Data.VoucherAsync("AGAIN", quantity: 1);
        var client = await LoginAsync(account);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var first = await ReadJsonAsync(await client.PostAsJsonAsync("api/Checkout/cod", Shipping("AGAIN")));
        await client.PostAsync($"api/Order/CancelOrder?OrderCode={first.GetProperty("orderCode").GetString()}", null);

        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var second = await client.PostAsJsonAsync("api/Checkout/cod", Shipping("AGAIN"));

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(0, await WithDbAsync(db => db.Vouchers.Where(v => v.VoucherCode == "AGAIN").Select(v => v.Quantity).SingleAsync()));
    }
}
