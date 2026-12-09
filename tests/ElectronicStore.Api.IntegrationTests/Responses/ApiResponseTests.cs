using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;

namespace ElectronicStore.Api.IntegrationTests.Responses;

/// <summary>Every response, from a controller or from the framework, is <c>{ success, data, message, error, traceId }</c>.</summary>
public class ApiResponseTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Data_comes_in_the_envelope()
    {
        var brand = await Data.BrandAsync("Samsung");

        var body = await ReadBodyAsync(await Client.GetAsync($"api/Brands/{brand.BrandId}"));

        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal("Samsung", body.GetProperty("data").GetProperty("brandName").GetString());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("message").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("error").ValueKind);
        Assert.False(string.IsNullOrEmpty(body.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task A_confirmation_has_a_message_and_no_data()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var body = await ReadBodyAsync(await client.DeleteAsync("api/Cart/clear"));

        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("data").ValueKind);
        Assert.Equal("All products removed from cart successfully.", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task A_use_case_failure_has_its_code_and_message()
    {
        var body = await AssertErrorAsync(await Client.GetAsync("api/Brands/999"), HttpStatusCode.NotFound, "Brand.NotFound");

        Assert.Equal("Brand not found.", body.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("data").ValueKind);
    }

    [Fact]
    public async Task Missing_token_and_missing_role_are_errors_too()
    {
        var (account, _) = await Data.CustomerAsync();
        var customer = await LoginAsync(account);

        await AssertErrorAsync(await Client.GetAsync("api/Cart"), HttpStatusCode.Unauthorized, "Auth.Unauthenticated");
        await AssertErrorAsync(await customer.PostAsync("api/Backup/start", null), HttpStatusCode.Forbidden, "Auth.Forbidden");
    }

    [Fact]
    public async Task Unknown_routes_are_errors_too()
    {
        await AssertErrorAsync(await Client.GetAsync("api/Nothing/here"), HttpStatusCode.NotFound, "Request.NotFound");
    }

    [Fact]
    public async Task Unreadable_json_lists_the_problem_without_parser_details()
    {
        using var content = new StringContent("{ \"username\": ", Encoding.UTF8, "application/json");

        var response = await Client.PostAsync("api/Auth/login", content);

        var body = await AssertErrorAsync(response, HttpStatusCode.BadRequest, "Validation.Failed");
        Assert.NotEqual(JsonValueKind.Null, body.GetProperty("error").GetProperty("details").ValueKind);
        Assert.DoesNotContain("System.Text.Json", body.ToString());
    }

    [Fact]
    public async Task Invalid_input_lists_the_errors_per_field()
    {
        var response = await Client.PostAsJsonAsync("api/Auth/login", new { username = "", password = "" });

        await AssertValidationErrorAsync(response, "Username", "Password");
    }
}
