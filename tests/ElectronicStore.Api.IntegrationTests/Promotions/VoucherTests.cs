using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Promotions;

public class VoucherTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static object Body(string code = "NEW10", string type = "amount", decimal value = 10_000, int days = 1) => new
    {
        voucherCode = code,
        voucherName = "New voucher",
        discountType = type,
        discountValue = value,
        quantity = 5,
        startDate = DateTime.Now,
        endDate = DateTime.Now.AddDays(days),
        isActive = true
    };

    private async Task<HttpClient> StaffAsync() => await LoginAsync((await Data.EmployeeAsync()).Account);

    [Fact]
    public async Task Vouchers_are_staff_only()
    {
        var (customer, _) = await Data.CustomerAsync();
        var client = await LoginAsync(customer);

        Assert.Equal(HttpStatusCode.Unauthorized, (await Client.GetAsync("api/Voucher")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("api/Voucher")).StatusCode);
    }

    [Fact]
    public async Task List_shows_voucher_fields_only()
    {
        await Data.VoucherAsync("LIST");
        var client = await StaffAsync();

        var voucher = (await ReadJsonAsync(await client.GetAsync("api/Voucher")))[0];

        Assert.Equal("LIST", voucher.GetProperty("voucherCode").GetString());
        Assert.False(voucher.TryGetProperty("isDeleted", out _));
    }

    [Fact]
    public async Task Duplicate_code_returns_400_even_when_the_other_voucher_is_deleted()
    {
        var deleted = await Data.VoucherAsync("TAKEN");
        var client = await StaffAsync();
        await client.DeleteAsync($"api/Voucher/{deleted.VoucherId}");

        var response = await client.PostAsJsonAsync("api/Voucher", Body("TAKEN"));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Voucher.CodeTaken");
    }

    [Fact]
    public async Task Invalid_values_are_rejected()
    {
        var client = await StaffAsync();

        var percent = await client.PostAsJsonAsync("api/Voucher", Body(type: "percent", value: 150));
        var dates = await client.PostAsJsonAsync("api/Voucher", Body(days: -1));

        await AssertValidationErrorAsync(percent, "DiscountValue");
        await AssertValidationErrorAsync(dates, "EndDate");
    }

    [Fact]
    public async Task Update_changes_the_voucher_and_returns_204()
    {
        var voucher = await Data.VoucherAsync("OLDCODE");
        var client = await StaffAsync();

        var response = await client.PutAsJsonAsync($"api/Voucher/{voucher.VoucherId}", Body("NEWCODE", value: 20_000));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var stored = await WithDbAsync(db => db.Vouchers.SingleAsync());
        Assert.Equal(("NEWCODE", 20_000m), (stored.VoucherCode, stored.DiscountValue));
    }

    [Fact]
    public async Task Missing_voucher_returns_404()
    {
        var client = await StaffAsync();

        await AssertProblemAsync(await client.GetAsync("api/Voucher/999"), HttpStatusCode.NotFound, "Voucher.NotFound");
    }
}
