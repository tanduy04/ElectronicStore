using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Contracts;

/// <summary>
/// Pins the exact strings the API uses for statuses, payment methods and discount types,
/// both in JSON responses and in request values, so switching to enums cannot change them.
/// </summary>
public class StatusFieldContractTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Order_list_returns_status_payment_method_and_payment_status_as_strings()
    {
        var (_, customer) = await Data.CustomerAsync();
        var order = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: "Shipping", paymentMethod: "VNPay");
        await Data.PaymentAsync(order, status: "Paid");
        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);

        var page = await ReadJsonAsync(await staff.GetAsync("api/Order/getAll"));
        var json = page.GetProperty("data")[0];

        Assert.Equal("Shipping", json.GetProperty("status").GetString());
        Assert.Equal("VNPay", json.GetProperty("paymentMethod").GetString());
        Assert.Equal("Paid", json.GetProperty("paymentStatus").GetString());
    }

    // The filter runs in SQL Server, whose default collation ignores case.
    [Theory]
    [InlineData("Shipping", 1)]
    [InlineData("shipping", 1)]
    [InlineData("2", 0)]
    [InlineData("Unknown", 0)]
    public async Task Order_filter_matches_the_status_name_ignoring_case(string status, int expected)
    {
        var (_, customer) = await Data.CustomerAsync();
        await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: "Shipping");
        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);

        var page = await ReadJsonAsync(await staff.GetAsync($"api/Order/filter?status={status}"));

        Assert.Equal(expected, page.GetProperty("data").GetArrayLength());
    }

    // Status changes compare in C#, so they are case-sensitive.
    [Theory]
    [InlineData("processing")]
    [InlineData("1")]
    public async Task Order_status_change_rejects_other_spellings(string newStatus)
    {
        var (_, customer) = await Data.CustomerAsync();
        var order = await Data.OrderAsync(customer.CustomerId, await Data.ProductAsync(), status: "Pending");
        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await staff.PutAsJsonAsync($"api/Order/update-status/{order.OrderCode}", newStatus);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("delivered")]
    [InlineData("1")]
    public async Task Import_status_change_rejects_other_spellings(string status)
    {
        var (staffAccount, staff) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        var import = await Data.ImportAsync(supplier.SupplierId, staff.EmployeeId, 1_000_000, status: "Pending");
        var client = await LoginAsync(staffAccount);

        var response = await client.PutAsync("api/Import/update-status", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["importId"] = import.ImportId.ToString(),
            ["status"] = status
        }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Import_list_returns_status_and_payment_status_as_strings()
    {
        var (staffAccount, staff) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        await Data.ImportAsync(supplier.SupplierId, staff.EmployeeId, 1_000_000, status: "Delivered");
        var client = await LoginAsync(staffAccount);

        var json = (await ReadJsonAsync(await client.GetAsync("api/Import/getall")))[0];

        Assert.Equal("Delivered", json.GetProperty("status").GetString());
        Assert.Equal("UnPaid", json.GetProperty("paymentStatus").GetString());
    }

    [Fact]
    public async Task Voucher_discount_type_is_lowercase_in_requests_responses_and_database()
    {
        var admin = await LoginAsync((await Data.AdminAsync()).Account);

        var created = await admin.PostAsJsonAsync("api/Voucher", new
        {
            voucherCode = "SALE10",
            voucherName = "Sale 10%",
            discountType = "percent",
            discountValue = 10,
            quantity = 5,
            startDate = DateTime.Now.AddDays(-1),
            endDate = DateTime.Now.AddDays(1),
            isActive = true
        });
        var list = await ReadJsonAsync(await admin.GetAsync("api/Voucher"));

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal("percent", list[0].GetProperty("discountType").GetString());
        Assert.Equal("percent", await WithDbAsync(db => db.Database
            .SqlQuery<string>($"SELECT DiscountType AS [Value] FROM Voucher").SingleAsync()));
    }
}
