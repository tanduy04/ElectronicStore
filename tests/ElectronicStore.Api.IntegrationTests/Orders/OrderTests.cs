using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Orders;

public class OrderTests(ApiFactory factory) : IntegrationTest(factory)
{
    private async Task<string> StatusOfAsync(string orderCode) =>
        (await WithDbAsync(db => db.Orders.Where(o => o.OrderCode == orderCode).Select(o => o.Status).SingleAsync())).ToString();

    private async Task<HttpClient> StaffAsync() => await LoginAsync((await Data.EmployeeAsync()).Account);

    [Theory]
    [InlineData("Pending", "Processing")]
    [InlineData("Processing", "Shipping")]
    [InlineData("Shipping", "Delivered")]
    public async Task Status_moves_forward_one_step_and_notifies_customer(string from, string to)
    {
        var (account, customer) = await Data.CustomerAsync();
        var order = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: from);
        var staff = await StaffAsync();

        var response = await staff.PutAsJsonAsync($"api/Order/update-status/{order.OrderCode}", to);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(to, await StatusOfAsync(order.OrderCode));
        Assert.Contains(Factory.Emails.Sent, e => e.Kind == "OrderStatus" && e.To == account.Email && e.Detail == $"{order.OrderCode}:{to}");
    }

    [Theory]
    [InlineData("Pending", "Shipping", HttpStatusCode.Conflict)]
    [InlineData("Shipping", "Processing", HttpStatusCode.Conflict)]
    [InlineData("Pending", "Cancelled", HttpStatusCode.Conflict)]
    [InlineData("Pending", "Unknown", HttpStatusCode.BadRequest)]
    public async Task Status_cannot_skip_go_back_or_use_unknown_values(string from, string to, HttpStatusCode expected)
    {
        var (_, customer) = await Data.CustomerAsync();
        var order = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: from);
        var staff = await StaffAsync();

        var response = await staff.PutAsJsonAsync($"api/Order/update-status/{order.OrderCode}", to);

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(from, await StatusOfAsync(order.OrderCode));
    }

    [Fact]
    public async Task Delivering_cod_order_marks_payment_paid_and_awards_one_point_per_million()
    {
        var (_, customer) = await Data.CustomerAsync(point: 1);
        var product = await Data.ProductAsync(sellPrice: 2_500_000);
        var order = await Data.OrderAsync(customer.CustomerId, product, quantity: 1, status: "Shipping");
        await Data.PaymentAsync(order);
        var staff = await StaffAsync();

        await staff.PutAsJsonAsync($"api/Order/update-status/{order.OrderCode}", "Delivered");

        await WithDbAsync(async db =>
        {
            Assert.Equal(PaymentStatus.Paid, (await db.Payments.SingleAsync(p => p.OrderCode == order.OrderCode)).Status);
            Assert.Equal(3, (await db.Customers.FindAsync(customer.CustomerId))!.Point);
        });
    }

    [Fact]
    public async Task Delivering_vnpay_order_awards_points_too()
    {
        var (_, customer) = await Data.CustomerAsync(point: 1);
        var product = await Data.ProductAsync(sellPrice: 5_000_000);
        var order = await Data.OrderAsync(customer.CustomerId, product, status: "Shipping", paymentMethod: "VNPay");
        var staff = await StaffAsync();

        await staff.PutAsJsonAsync($"api/Order/update-status/{order.OrderCode}", "Delivered");

        Assert.Equal(6, await WithDbAsync(async db => (await db.Customers.FindAsync(customer.CustomerId))!.Point));
    }

    [Fact]
    public async Task Customer_can_cancel_own_pending_order_and_stock_is_restored()
    {
        var (account, customer) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 5);
        var order = await Data.OrderAsync(customer.CustomerId, product, quantity: 2);
        var client = await LoginAsync(account);

        var response = await client.PostAsync($"api/Order/CancelOrder?OrderCode={order.OrderCode}", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Cancelled", await StatusOfAsync(order.OrderCode));
        Assert.Equal(7, await WithDbAsync(async db => (await db.Products.FindAsync(product.ProductId))!.StockQuantity));
        Assert.Contains(Factory.Emails.Sent, e => e.Kind == "OrderStatus" && e.Detail == $"{order.OrderCode}:Cancelled");
    }

    [Fact]
    public async Task Customer_cannot_cancel_someone_elses_order()
    {
        var (_, owner) = await Data.CustomerAsync();
        var (intruder, _) = await Data.CustomerAsync();
        var order = await Data.OrderAsync(owner.CustomerId, await Data.ProductAsync());
        var client = await LoginAsync(intruder);

        var response = await client.PostAsync($"api/Order/CancelOrder?OrderCode={order.OrderCode}", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Pending", await StatusOfAsync(order.OrderCode));
    }

    [Fact]
    public async Task Only_pending_orders_can_be_cancelled()
    {
        var (_, customer) = await Data.CustomerAsync();
        var order = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: "Shipping");
        var staff = await StaffAsync();

        var response = await staff.PostAsync($"api/Order/CancelOrder?OrderCode={order.OrderCode}", null);

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "Order.NotPending");
    }

    [Fact]
    public async Task Cancelling_gives_back_used_points()
    {
        var (account, customer) = await Data.CustomerAsync(point: 0);
        var order = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync());
        await WithDbAsync(async db =>
        {
            var o = await db.Orders.SingleAsync(x => x.OrderCode == order.OrderCode);
            o.UsePoint = true;
            o.PointsUsed = 5;
            o.DiscountPoint = 50_000;
            await db.SaveChangesAsync();
        });
        var client = await LoginAsync(account);

        await client.PostAsync($"api/Order/CancelOrder?OrderCode={order.OrderCode}", null);

        Assert.Equal(5, await WithDbAsync(async db => (await db.Customers.FindAsync(customer.CustomerId))!.Point));
    }

    [Fact]
    public async Task Refund_is_staff_only_and_needs_a_cancelled_paid_order()
    {
        var (_, customer) = await Data.CustomerAsync();
        var paid = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: "Cancelled", paymentMethod: "VNPay");
        await Data.PaymentAsync(paid, "Paid");
        var unpaid = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: "Cancelled");
        await Data.PaymentAsync(unpaid, "UnPaid");
        var active = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: "Pending");

        var staff = await StaffAsync();

        var anonymous = await Client.PutAsync($"api/Order/Refund?OrderCode={paid.OrderCode}", null);
        var refunded = await staff.PutAsync($"api/Order/Refund?OrderCode={paid.OrderCode}", null);
        var notPaid = await staff.PutAsync($"api/Order/Refund?OrderCode={unpaid.OrderCode}", null);
        var notCancelled = await staff.PutAsync($"api/Order/Refund?OrderCode={active.OrderCode}", null);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.OK, refunded.StatusCode);
        Assert.Equal(PaymentStatus.Refunded, await WithDbAsync(db => db.Payments.Where(p => p.OrderCode == paid.OrderCode).Select(p => p.Status).SingleAsync()));
        await AssertProblemAsync(notPaid, HttpStatusCode.Conflict, "Order.NotRefundable");
        await AssertProblemAsync(notCancelled, HttpStatusCode.Conflict, "Order.NotRefundable");
    }

    [Fact]
    public async Task Customer_sees_only_own_orders_newest_first()
    {
        var (account, me) = await Data.CustomerAsync();
        var (_, other) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        var older = await Data.OrderAsync(me.CustomerId, product, orderDate: DateTime.Now.AddDays(-2));
        var newer = await Data.OrderAsync(me.CustomerId, product, orderDate: DateTime.Now.AddDays(-1));
        await Data.OrderAsync(other.CustomerId, product);
        var client = await LoginAsync(account);

        var orders = (await ReadJsonAsync(await client.GetAsync("api/Order/getByCustomer"))).EnumerateArray()
            .Select(o => o.GetProperty("orderCode").GetString()).ToList();

        Assert.Equal([newer.OrderCode, older.OrderCode], orders);
    }

    [Fact]
    public async Task Staff_page_through_orders_and_filter_by_status_in_any_case()
    {
        var (_, customer) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.OrderAsync(customer.CustomerId, product, orderDate: DateTime.Now.AddDays(-1));
        var newest = await Data.OrderAsync(customer.CustomerId, product, status: "Shipping");
        var staff = await StaffAsync();

        var page = await ReadJsonAsync(await staff.GetAsync("api/Order/getAll?pageNumber=1&pageSize=1"));
        var shipping = await ReadJsonAsync(await staff.GetAsync("api/Order/filter?status=shipping"));
        var unknown = await ReadJsonAsync(await staff.GetAsync("api/Order/filter?status=nope"));

        Assert.Equal((2, 2), (page.GetProperty("totalRecords").GetInt32(), page.GetProperty("totalPages").GetInt32()));
        Assert.Equal(newest.OrderCode, page.GetProperty("data")[0].GetProperty("orderCode").GetString());
        Assert.Equal(1, shipping.GetProperty("totalRecords").GetInt32());
        Assert.Equal(0, unknown.GetProperty("totalRecords").GetInt32());
    }

    [Fact]
    public async Task Unknown_order_code_returns_404()
    {
        var staff = await StaffAsync();

        await AssertProblemAsync(await staff.GetAsync("api/Order/getByOrderCode/NOPE"), HttpStatusCode.NotFound, "Order.NotFound");
    }
}
