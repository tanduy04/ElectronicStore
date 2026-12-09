using ElectronicStore.Api.IntegrationTests.Infrastructure;

namespace ElectronicStore.Api.IntegrationTests.Statistics;

public class StatisticsTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static readonly DateTime Day = new(2026, 3, 15, 10, 0, 0);

    /// <summary>
    /// Delivered orders count as revenue and delivered imports as expense;
    /// everything else is ignored.
    /// </summary>
    private async Task<HttpClient> SeedAsync()
    {
        var (staffAccount, staff) = await Data.EmployeeAsync();
        var (_, customer) = await Data.CustomerAsync();
        var supplier = await Data.SupplierAsync();
        var product = await Data.ProductAsync(sellPrice: 1_000_000);

        await Data.OrderAsync(customer.CustomerId, product, quantity: 3, status: "Delivered", orderDate: Day);
        await Data.OrderAsync(customer.CustomerId, product, quantity: 1, status: "Delivered", orderDate: Day.AddHours(5));
        await Data.OrderAsync(customer.CustomerId, product, quantity: 9, status: "Pending", orderDate: Day);
        await Data.OrderAsync(customer.CustomerId, product, quantity: 2, status: "Delivered", orderDate: Day.AddDays(-1));
        await Data.OrderAsync(customer.CustomerId, product, quantity: 5, status: "Delivered", orderDate: Day.AddMonths(-1));

        await Data.ImportAsync(supplier.SupplierId, staff.EmployeeId, 1_500_000, "Delivered", Day);
        await Data.ImportAsync(supplier.SupplierId, staff.EmployeeId, 9_000_000, "Pending", Day);

        return await LoginAsync(staffAccount);
    }

    private static void AssertTotals(System.Text.Json.JsonElement body, decimal revenue, decimal expense)
    {
        Assert.Equal(revenue, body.GetProperty("totalRevenue").GetDecimal());
        Assert.Equal(expense, body.GetProperty("totalExpense").GetDecimal());
        Assert.Equal(revenue - expense, body.GetProperty("profit").GetDecimal());
    }

    [Fact]
    public async Task By_day_counts_only_delivered_orders_and_imports_of_that_day()
    {
        var client = await SeedAsync();

        var body = await ReadJsonAsync(await client.GetAsync("api/Statistics/by-day?date=2026-03-15"));

        Assert.Equal("2026-03-15", body.GetProperty("period").GetString());
        AssertTotals(body, revenue: 4_000_000, expense: 1_500_000);
    }

    [Fact]
    public async Task By_month_sums_the_whole_month()
    {
        var client = await SeedAsync();

        var body = await ReadJsonAsync(await client.GetAsync("api/Statistics/by-month?month=3&year=2026"));

        Assert.Equal("3/2026", body.GetProperty("period").GetString());
        AssertTotals(body, revenue: 6_000_000, expense: 1_500_000);
    }

    [Fact]
    public async Task By_year_sums_the_whole_year()
    {
        var client = await SeedAsync();

        var body = await ReadJsonAsync(await client.GetAsync("api/Statistics/by-year?year=2026"));

        AssertTotals(body, revenue: 11_000_000, expense: 1_500_000);
    }

    [Fact]
    public async Task By_month_rejects_a_month_out_of_range()
    {
        var (staffAccount, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staffAccount);

        await AssertValidationErrorAsync(await client.GetAsync("api/Statistics/by-month?month=13&year=2026"), "Month");
    }

    [Fact]
    public async Task By_year_rejects_a_year_out_of_range()
    {
        var (staffAccount, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staffAccount);

        await AssertValidationErrorAsync(await client.GetAsync("api/Statistics/by-year?year=0"), "Year");
    }

    [Fact]
    public async Task Customers_cannot_read_statistics()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        Assert.Equal(System.Net.HttpStatusCode.Forbidden, (await client.GetAsync("api/Statistics/by-year")).StatusCode);
    }
}
